// === TẦNG NGHIỆP VỤ (BLL - BUSINESS LOGIC LAYER) CHO BÀI THUỐC ===
using DuocLieuMVC.DAL;
using DuocLieuMVC.Models.DatabaseFirst;
using DuocLieuMVC.ViewModels;

namespace DuocLieuMVC.BLL;

// Giao diện Tầng nghiệp vụ xử lý tra cứu và chi tiết Bài thuốc
public interface IBaiThuocBll
{
    // Lấy dữ liệu trang danh mục bài thuốc (tổng hợp thành phần cây, bệnh liên quan, tác dụng phụ và thống kê)
    Task<BaiThuocIndexVm> GetLookupPageAsync(string? keyword);

    // Lấy dữ liệu chi tiết đầy đủ của một bài thuốc theo mã bài thuốc
    Task<BaiThuocItemVm?> GetDetailAsync(int id);
}

// Cài đặt Tầng nghiệp vụ Bài thuốc: nhận thực thể từ BaiThuocDal, xử lý định dạng và đóng gói ViewModel cho UI
public sealed class BaiThuocBll : IBaiThuocBll
{
    // Tham chiếu Tầng dữ liệu Bài thuốc
    private readonly IBaiThuocDal _dal;

    public BaiThuocBll(IBaiThuocDal dal) => _dal = dal;

    public async Task<BaiThuocIndexVm> GetLookupPageAsync(string? keyword)
    {
        // Gọi Tầng dữ liệu (DAL) truy vấn danh sách bài thuốc kèm JOIN 3 bảng liên kết
        var remedies = await _dal.GetAllWithDetailsAsync(keyword);

        // Chuyển đổi từng thực thể bài thuốc sang ViewModel chuẩn hóa
        var items = remedies.Select(MapToVm).ToList();

        // Tính toán các chỉ số thống kê trực tiếp từ kết quả truy vấn CSDL
        return new BaiThuocIndexVm
        {
            Title = "Danh mục bài thuốc",
            Description = "Tra cứu chi tiết bài thuốc gồm thành phần cây dược liệu, bộ phận dùng, liều lượng, đơn vị tính, cách dùng và tác dụng phụ từ CSDL.",
            Query = keyword?.Trim() ?? string.Empty,
            TotalRemedies = items.Count,
            TotalPlantsUsed = remedies
                .SelectMany(r => r.ThanhPhanBaiThuocs)
                .Select(tp => tp.MaCay)
                .Distinct()
                .Count(),
            TotalDiseasesCovered = remedies
                .SelectMany(r => r.BaiThuocBenhs)
                .Select(b => b.MaBenh)
                .Distinct()
                .Count(),
            TotalSideEffectsCount = remedies
                .SelectMany(r => r.BaiThuocTacDungPhus)
                .Select(t => t.MaTDP)
                .Distinct()
                .Count(),
            Items = items
        };
    }

    public async Task<BaiThuocItemVm?> GetDetailAsync(int id)
    {
        if (id <= 0)
        {
            return null;
        }

        // Gọi Tầng dữ liệu (DAL) lấy chi tiết bài thuốc kèm đầy đủ thành phần, bệnh và tác dụng phụ
        var remedy = await _dal.GetByIdWithDetailsAsync(id);
        return remedy is null ? null : MapToVm(remedy);
    }

    // Hàm nghiệp vụ ánh xạ thực thể BaiThuoc (kèm navigation) sang BaiThuocItemVm
    private static BaiThuocItemVm MapToVm(BaiThuoc item)
    {
        // Danh sách thành phần bài thuốc (Bài thuốc <-> Thành phần bài thuốc <-> Cây dược liệu)
        var ingredients = item.ThanhPhanBaiThuocs
            .OrderBy(link => link.MaCayNavigation.TenCay)
            .Select(link =>
            {
                // Định dạng chuỗi liều lượng + đơn vị tính (ví dụ: "12 g")
                var dosageText = link.LieuLuong.HasValue
                    ? $"{link.LieuLuong.Value:0.###} {link.DonVi}".Trim()
                    : (!string.IsNullOrWhiteSpace(link.DonVi) ? link.DonVi.Trim() : null);

                // Lấy ảnh đại diện của cây dược liệu (nếu đã nạp bảng AnhCay)
                var imageUrl = link.MaCayNavigation.AnhCays
                    .OrderByDescending(anh => anh.LaAnhDaiDien)
                    .Select(anh => anh.DuongDan)
                    .FirstOrDefault() ?? "/images/plants/default.svg";

                return new BaiThuocPlantRefVm
                {
                    PlantId = link.MaCay,
                    PlantName = link.MaCayNavigation.TenCay,
                    ScientificName = link.MaCayNavigation.TenKhoaHoc,
                    ImageUrl = imageUrl,
                    // Bộ phận của thành phần thuộc từng bài thuốc.
                    UsedPart = link.BoPhanDung.Trim(),
                    DosageValue = link.LieuLuong,
                    Unit = link.DonVi,
                    DosageText = dosageText,
                    Note = link.GhiChu
                };
            })
            .ToList();

        // Danh sách bệnh liên kết kèm công dụng hỗ trợ điều trị từ bảng BaiThuocBenh
        var diseaseLinks = item.BaiThuocBenhs
            .OrderBy(link => link.MaBenhNavigation.TenBenh)
            .Select(link => new BaiThuocDiseaseRefVm
            {
                DiseaseId = link.MaBenh,
                DiseaseName = link.MaBenhNavigation.TenBenh,
                Note = link.GhiChu
            })
            .ToList();

        // Chuỗi tên bệnh ngắn gọn kèm ghi chú (phục vụ lọc nhanh trên trang danh sách)
        var diseases = diseaseLinks
            .Select(link => string.IsNullOrWhiteSpace(link.Note)
                ? link.DiseaseName
                : $"{link.DiseaseName} ({link.Note})")
            .ToList();

        // Danh sách cảnh báo tác dụng phụ từ bảng BaiThuocTacDungPhu <-> TacDungPhu
        var sideEffects = item.BaiThuocTacDungPhus
            .OrderBy(link => link.MaTDPNavigation.TenTDP)
            .Select(link => new BaiThuocSideEffectVm
            {
                Name = link.MaTDPNavigation.TenTDP,
                Severity = link.MaTDPNavigation.MucDo,
                Description = link.MaTDPNavigation.MoTa,
                HandlingMethod = link.MaTDPNavigation.CachXuLy,
                Caution = string.Join(
                    " · ",
                    new[] { link.MaTDPNavigation.LuuY, link.LuuY }
                        .Where(v => !string.IsNullOrWhiteSpace(v)))
            })
            .ToList();

        return new BaiThuocItemVm
        {
            Id = item.MaBaiThuoc,
            Name = item.TenBaiThuoc,
            Preparation = item.CachBaoChe,
            Usage = item.CachDung,
            Dosage = item.LieuLuongDung,
            Caution = item.LuuY,
            ReferenceSource = item.NguonThamKhao,
            Ingredients = ingredients,
            DiseaseLinks = diseaseLinks,
            Diseases = diseases,
            SideEffects = sideEffects
        };
    }
}
