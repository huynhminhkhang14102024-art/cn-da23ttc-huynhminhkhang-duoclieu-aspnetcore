// === TẦNG NGHIỆP VỤ (BLL - BUSINESS LOGIC LAYER) CHO QUY TRÌNH CANH TÁC ===
using DuocLieuMVC.DAL;
using DuocLieuMVC.Models.DatabaseFirst;
using DuocLieuMVC.ViewModels;

namespace DuocLieuMVC.BLL;

// Giao diện Tầng nghiệp vụ xử lý tra cứu Quy trình trồng, chăm sóc và thu hái dược liệu
public interface IQuyTrinhBll
{
    // Lấy danh sách đầy đủ quy trình canh tác kèm bộ lọc theo từ khóa hoặc theo từng loài cây (ví dụ: Atiso)
    Task<QuyTrinhIndexVm> GetLookupPageAsync(string? keyword, int? maCay = null);

    // Lấy chi tiết một quy trình canh tác theo mã
    Task<QuyTrinhItemVm?> GetDetailAsync(int id);
}

// Cài đặt Tầng nghiệp vụ Quy trình canh tác: lấy trọn vẹn mục đích, kỹ thuật trồng, chăm sóc, thu hái
public sealed class QuyTrinhBll : IQuyTrinhBll
{
    // Tham chiếu Tầng dữ liệu Quy trình canh tác
    private readonly IQuyTrinhDal _dal;

    public QuyTrinhBll(IQuyTrinhDal dal) => _dal = dal;

    public async Task<QuyTrinhIndexVm> GetLookupPageAsync(string? keyword, int? maCay = null)
    {
        // Gọi Tầng dữ liệu (DAL) truy vấn bảng QuyTrinhCanhTac JOIN CayDuocLieu, AnhCay, NhomCay
        var processes = await _dal.GetAllWithPlantAsync(keyword, maCay);

        // Lấy danh sách cây có quy trình để đổ vào hộp chọn lọc theo từng loài cây
        var plantOptions = await _dal.GetPlantsWithProcessesAsync();

        // Ánh xạ sang ViewModel đầy đủ mọi giai đoạn trồng, chăm sóc, thu hái, ghi chú
        var items = processes.Select(MapToVm).ToList();

        return new QuyTrinhIndexVm
        {
            Title = "Quy trình trồng & thu hái",
            Description = "Tra cứu quy trình theo cây, mục đích sử dụng, cách trồng, chăm sóc và thu hái.",
            Query = keyword?.Trim() ?? string.Empty,
            SelectedPlantId = maCay is > 0 ? maCay : null,
            PlantOptions = plantOptions
                .Select(p => new PlantOptionVm { PlantId = p.PlantId, PlantName = p.PlantName })
                .ToList(),
            TotalProcesses = items.Count,
            TotalPlants = items.Select(item => item.PlantId).Distinct().Count(),
            Items = items
        };
    }

    public async Task<QuyTrinhItemVm?> GetDetailAsync(int id)
    {
        if (id <= 0)
        {
            return null;
        }

        var process = await _dal.GetByIdWithPlantAsync(id);
        return process is null ? null : MapToVm(process);
    }

    // Hàm ánh xạ thực thể QuyTrinhCanhTac kèm thông tin cây sang QuyTrinhItemVm
    private static QuyTrinhItemVm MapToVm(QuyTrinhCanhTac item)
    {
        var imageUrl = item.MaCayNavigation.AnhCays
            .OrderByDescending(anh => anh.LaAnhDaiDien)
            .Select(anh => anh.DuongDan)
            .FirstOrDefault() ?? "/images/plants/default.svg";

        return new QuyTrinhItemVm
        {
            Id = item.MaQuyTrinh,
            PlantId = item.MaCay,
            PlantName = item.MaCayNavigation.TenCay,
            ScientificName = item.MaCayNavigation.TenKhoaHoc,
            UsedPart = item.MaCayNavigation.BoPhanDung,
            GroupName = item.MaCayNavigation.MaNhomNavigation?.TenNhom,
            ImageUrl = imageUrl,
            Name = item.TenQuyTrinh,
            Purpose = item.MucDichSuDung,
            Planting = item.QuyTrinhTrong,
            Care = item.ChamSoc,
            Harvest = item.ThuHai,
            Notes = item.GhiChu,
            ReferenceSource = item.NguonThamKhao
        };
    }
}
