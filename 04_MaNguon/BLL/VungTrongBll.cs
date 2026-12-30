// === TẦNG NGHIỆP VỤ (BLL - BUSINESS LOGIC LAYER) CHO VÙNG TRỒNG ===
using DuocLieuMVC.DAL;
using DuocLieuMVC.ViewModels;

namespace DuocLieuMVC.BLL;

// Giao diện Tầng nghiệp vụ xử lý tra cứu Vùng trồng dược liệu
public interface IVungTrongBll
{
    // Lấy dữ liệu trang vùng trồng dược liệu (chỉ xuất các trường thực tế: tên vùng, địa chỉ, quy mô, diện tích, ghi chú và cây trồng)
    Task<VungTrongIndexVm> GetLookupPageAsync(string? keyword);
}

// Cài đặt Tầng nghiệp vụ Vùng trồng: đọc số liệu một lần cho mỗi mã vùng.
public sealed class VungTrongBll : IVungTrongBll
{
    // Tham chiếu Tầng dữ liệu Vùng trồng
    private readonly IVungTrongDal _dal;

    public VungTrongBll(IVungTrongDal dal) => _dal = dal;

    public async Task<VungTrongIndexVm> GetLookupPageAsync(string? keyword)
    {
        // Gọi Tầng dữ liệu (DAL) truy vấn danh sách vùng trồng kèm JOIN bảng CayVungTrong -> CayDuocLieu
        var regions = await _dal.GetAllWithPlantsAsync(keyword);

        // Chuyển đổi sang VungTrongItemVm, chỉ lấy đúng thuộc tính địa lý, quy mô, diện tích và cây trồng
        var items = regions.Select(v => new VungTrongItemVm
        {
            Id = v.MaVung,
            Name = v.TenVung,
            Address = v.DiaChi,
            Scale = v.QuyMo,
            Area = v.DienTich,
            Cost = v.ChiPhi,
            Revenue = v.DoanhThu,
            Notes = v.GhiChu,
            Plants = v.CayVungTrongs
                .OrderBy(link => link.MaCayNavigation.TenCay)
                .Select(link => new VungTrongPlantRefVm
                {
                    PlantId = link.MaCay,
                    PlantName = link.MaCayNavigation.TenCay,
                    PlantArea = link.DienTichTrong,
                    Notes = link.GhiChu
                })
                .ToList()
        }).ToList();

        // Đóng gói danh sách vùng trồng và thống kê diện tích/số cây thực tế từ CSDL
        return new VungTrongIndexVm
        {
            Title = "Vùng trồng dược liệu",
            Description = "Thông tin tên vùng trồng, địa chỉ canh tác, quy mô, diện tích và các loài cây dược liệu trồng tại từng vùng theo CSDL.",
            Query = keyword?.Trim() ?? string.Empty,
            TotalRegions = items.Count,
            TotalLinkedPlants = regions
                .SelectMany(r => r.CayVungTrongs)
                .Select(c => c.MaCay)
                .Distinct()
                .Count(),
            // Chỉ có tổng đầy đủ khi từng vùng đều đã khai báo diện tích.
            TotalArea = items.Count > 0 && items.All(v => v.Area.HasValue) ? items.Sum(v => v.Area) : null,
            Items = items
        };
    }
}
