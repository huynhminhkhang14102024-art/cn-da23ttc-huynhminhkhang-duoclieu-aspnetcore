// === TẦNG NGHIỆP VỤ (BLL - BUSINESS LOGIC LAYER) CHO BỆNH ===
using DuocLieuMVC.DAL;
using DuocLieuMVC.ViewModels;

namespace DuocLieuMVC.BLL;

// Giao diện Tầng nghiệp vụ xử lý tra cứu theo Bệnh
public interface IBenhBll
{
    // Lấy dữ liệu trang tra cứu bệnh kèm danh sách cây dược liệu và bài thuốc điều trị từng bệnh
    Task<BenhIndexVm> GetLookupPageAsync(string? keyword, int? maBenh = null);
}

// Cài đặt Tầng nghiệp vụ Bệnh: liên kết Benh <-> CongDungCay <-> CayDuocLieu và Benh <-> BaiThuocBenh <-> BaiThuoc
public sealed class BenhBll : IBenhBll
{
    // Tham chiếu Tầng dữ liệu Bệnh
    private readonly IBenhDal _dal;

    public BenhBll(IBenhDal dal) => _dal = dal;

    public async Task<BenhIndexVm> GetLookupPageAsync(string? keyword, int? maBenh = null)
    {
        // Gọi Tầng dữ liệu (DAL) truy vấn bảng Benh kèm JOIN sang CayDuocLieu và BaiThuoc
        var diseases = await _dal.GetAllWithRelationsAsync(keyword, maBenh);

        // Ánh xạ sang danh sách BenhItemVm với đầy đủ TenBenh, TrieuChung, MoTaBenh và liên kết điều trị
        var items = diseases.Select(b => new BenhItemVm
        {
            Id = b.MaBenh,
            Name = b.TenBenh,
            Symptoms = b.TrieuChung,
            Description = b.MoTaBenh,
            // Gom nhóm theo mã cây để tránh lặp nếu một cây có nhiều dòng công dụng cho cùng 1 bệnh
            Plants = b.CongDungCays
                .OrderBy(cd => cd.MaCayNavigation.TenCay)
                .GroupBy(cd => cd.MaCay)
                .Select(g =>
                {
                    var first = g.First();
                    return new BenhPlantRefVm
                    {
                        PlantId = first.MaCay,
                        PlantName = first.MaCayNavigation.TenCay,
                        UsedPart = first.MaCayNavigation.BoPhanDung,
                        UseSummary = string.Join("; ", g.Select(x => x.CongDung).Where(s => !string.IsNullOrWhiteSpace(s)).Distinct())
                    };
                })
                .ToList(),
            // Danh sách bài thuốc liên kết điều trị bệnh này
            Remedies = b.BaiThuocBenhs
                .OrderBy(bb => bb.MaBaiThuocNavigation.TenBaiThuoc)
                .Select(bb => new BenhRemedyRefVm
                {
                    RemedyId = bb.MaBaiThuoc,
                    RemedyName = bb.MaBaiThuocNavigation.TenBaiThuoc,
                    Note = bb.GhiChu
                })
                .ToList()
        }).ToList();

        // Đóng gói kết quả kèm các thống kê thực tế từ CSDL
        return new BenhIndexVm
        {
            Title = "Tra cứu theo bệnh",
            Description = "Danh mục từng bệnh lý tách biệt kèm triệu chứng, mô tả bệnh, cây dược liệu hỗ trợ và bài thuốc điều trị truy vấn trực tiếp từ SQL Server.",
            Query = keyword?.Trim() ?? string.Empty,
            SelectedDiseaseId = maBenh,
            TotalDiseases = items.Count,
            TotalLinkedPlants = items
                .SelectMany(x => x.Plants)
                .Select(p => p.PlantId)
                .Distinct()
                .Count(),
            TotalLinkedRemedies = items
                .SelectMany(x => x.Remedies)
                .Select(r => r.RemedyId)
                .Distinct()
                .Count(),
            Items = items
        };
    }
}
