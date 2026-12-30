// === TẦNG NGHIỆP VỤ (BLL) CHO CÔNG DỤNG, CÂY DƯỢC LIỆU VÀ THỐNG KÊ TỔNG QUAN ===
using DuocLieuMVC.DAL;
using DuocLieuMVC.Models.DatabaseFirst;
using DuocLieuMVC.ViewModels;

namespace DuocLieuMVC.BLL;

// Giao diện Tầng nghiệp vụ xử lý tra cứu Công dụng dược liệu
public interface ICongDungBll
{
    // Lấy danh sách công dụng dược liệu kèm thống kê cây và bệnh liên kết
    Task<CongDungIndexVm> GetLookupPageAsync(string? keyword, int? maBenh = null);
}

// Cài đặt Tầng nghiệp vụ Công dụng dược liệu
public sealed class CongDungBll : ICongDungBll
{
    private readonly ICongDungDal _dal;

    public CongDungBll(ICongDungDal dal) => _dal = dal;

    public async Task<CongDungIndexVm> GetLookupPageAsync(string? keyword, int? maBenh = null)
    {
        // Gọi Tầng dữ liệu (DAL) lấy công dụng kèm cây, nhóm cây, ảnh đại diện và bệnh
        var rows = await _dal.GetAllWithDetailsAsync(keyword, maBenh);

        var items = rows.Select(item => new CongDungItemVm
        {
            Id = item.MaCongDung,
            PlantId = item.MaCay,
            PlantName = item.MaCayNavigation.TenCay,
            ScientificName = item.MaCayNavigation.TenKhoaHoc,
            PlantGroup = item.MaCayNavigation.MaNhomNavigation?.TenNhom ?? string.Empty,
            UsedPart = item.MaCayNavigation.BoPhanDung,
            ImageUrl = item.MaCayNavigation.AnhCays
                .OrderByDescending(anh => anh.LaAnhDaiDien)
                .Select(anh => anh.DuongDan)
                .FirstOrDefault() ?? "/images/plants/default.svg",
            DiseaseId = item.MaBenh,
            DiseaseName = item.MaBenhNavigation.TenBenh,
            DiseaseSymptom = item.MaBenhNavigation.TrieuChung,
            UseDescription = item.CongDung,
            Caution = item.LuuY,
            ReferenceSource = item.NguonThamKhao
        }).ToList();

        return new CongDungIndexVm
        {
            Title = "Công dụng dược liệu",
            Description = "Tra cứu công dụng theo cây dược liệu, bệnh và lưu ý sử dụng.",
            Query = keyword?.Trim() ?? string.Empty,
            SelectedDiseaseId = maBenh,
            TotalUses = items.Count,
            TotalPlants = items.Select(item => item.PlantId).Distinct().Count(),
            TotalDiseases = items.Select(item => item.DiseaseId).Distinct().Count(),
            Items = items
        };
    }
}

// Kết quả tổng hợp cho Trang chủ
public sealed record HomePageData(
    int PlantCount,
    int RemedyCount,
    int DiseaseCount,
    int RegionCount,
    List<string> PopularPlants,
    List<CayDuocLieu> LatestPlants);

// Kết quả phân trang danh mục Cây dược liệu
public sealed record PlantCatalogPageData(
    List<CayDuocLieu> Items,
    int Total,
    int Page,
    int TotalPages,
    List<NhomCay> Groups,
    int AllPlantCount,
    Dictionary<int, int> GroupCounts);

// Giao diện Tầng nghiệp vụ cho Cây dược liệu, Trang chủ, Trang giới thiệu và Yêu thích
public interface ICayDuocLieuBll
{
    Task<HomePageData> GetHomePageDataAsync();
    Task<AboutStatsVm> GetAboutStatsAsync();
    Task<PlantCatalogPageData> GetCatalogPageAsync(string? keyword, int? maNhom, string? sort, int page, int pageSize = 6);
    Task<CayDuocLieu?> GetDetailAsync(int id);
    Task<List<CayDuocLieu>> GetByIdsOrderedAsync(IReadOnlyList<int> ids);
    Task<List<CayDuocLieu>> GetRecentExcludingAsync(IReadOnlyCollection<int> recentIds, int excludePlantId, int take = 4);
    Task<bool> ExistsAsync(int id);
}

// Cài đặt Tầng nghiệp vụ Cây dược liệu: tổng hợp truy vấn từ các DAL, không để Controller gọi trực tiếp DbContext
public sealed class CayDuocLieuBll : ICayDuocLieuBll
{
    private readonly ICayDuocLieuDal _cayDal;
    private readonly IBaiThuocDal _baiThuocDal;
    private readonly IBenhDal _benhDal;
    private readonly IVungTrongDal _vungTrongDal;
    private readonly IQuyTrinhDal _quyTrinhDal;

    public CayDuocLieuBll(
        ICayDuocLieuDal cayDal,
        IBaiThuocDal baiThuocDal,
        IBenhDal benhDal,
        IVungTrongDal vungTrongDal,
        IQuyTrinhDal quyTrinhDal)
    {
        _cayDal = cayDal;
        _baiThuocDal = baiThuocDal;
        _benhDal = benhDal;
        _vungTrongDal = vungTrongDal;
        _quyTrinhDal = quyTrinhDal;
    }

    public async Task<HomePageData> GetHomePageDataAsync()
    {
        // Thực hiện tuần tự vì EF Core DbContext không hỗ trợ truy vấn đồng thời trên cùng 1 instance
        var plantCount = await _cayDal.CountAllAsync();
        var popularPlants = await _cayDal.GetPopularNamesAsync(4);
        var remedyCount = await _baiThuocDal.CountAsync();
        var diseaseCount = await _benhDal.CountAsync();
        var regionCount = await _vungTrongDal.CountAsync();
        var latestPlants = await _cayDal.GetLatestPlantsAsync(6);

        return new HomePageData(
            plantCount,
            remedyCount,
            diseaseCount,
            regionCount,
            popularPlants,
            latestPlants);
    }

    public async Task<AboutStatsVm> GetAboutStatsAsync()
    {
        // Đếm toàn bộ số liệu thống kê thực tế từ SQL Server cho trang Giới thiệu
        var plantCount = await _cayDal.CountAllAsync();
        var groups = await _cayDal.GetAllGroupsAsync();
        var remedyCount = await _baiThuocDal.CountAsync();
        var diseaseCount = await _benhDal.CountAsync();
        var regionCount = await _vungTrongDal.CountAsync();
        var processCount = await _quyTrinhDal.CountAsync();

        return new AboutStatsVm
        {
            PlantCount = plantCount,
            GroupCount = groups.Count,
            RemedyCount = remedyCount,
            DiseaseCount = diseaseCount,
            RegionCount = regionCount,
            ProcessCount = processCount
        };
    }

    public async Task<PlantCatalogPageData> GetCatalogPageAsync(string? keyword, int? maNhom, string? sort, int page, int pageSize = 6)
    {
        var normalizedSort = sort is "za" ? "za" : "az";
        var requestedPage = Math.Max(page, 1);

        var (items, total) = await _cayDal.SearchPagedAsync(keyword, maNhom, normalizedSort, requestedPage, pageSize);
        var totalPages = (int)Math.Ceiling(total / (double)pageSize);
        var safePage = totalPages == 0 ? 1 : Math.Min(requestedPage, totalPages);

        var groups = await _cayDal.GetAllGroupsAsync();
        var allPlantCount = await _cayDal.CountAllAsync();
        var groupCounts = await _cayDal.GetPlantCountsByGroupAsync();

        return new PlantCatalogPageData(items, total, safePage, totalPages, groups, allPlantCount, groupCounts);
    }

    public Task<CayDuocLieu?> GetDetailAsync(int id) => _cayDal.GetDetailByIdAsync(id);

    public async Task<List<CayDuocLieu>> GetByIdsOrderedAsync(IReadOnlyList<int> ids)
    {
        if (ids.Count == 0)
        {
            return new List<CayDuocLieu>();
        }

        var plants = await _cayDal.GetByIdsAsync(ids);
        var byId = plants.ToDictionary(p => p.MaCay);

        // Giữ đúng thứ tự người dùng đã thêm vào mục yêu thích
        return ids.Where(byId.ContainsKey).Select(id => byId[id]).ToList();
    }

    public async Task<List<CayDuocLieu>> GetRecentExcludingAsync(IReadOnlyCollection<int> recentIds, int excludePlantId, int take = 4)
    {
        var targetIds = recentIds.Where(id => id != excludePlantId).Distinct().ToList();
        if (targetIds.Count == 0)
        {
            return new List<CayDuocLieu>();
        }

        // Session đã đưa cây mới xem lên đầu. Giữ thứ tự đó sau khi truy vấn SQL.
        var plants = await GetByIdsOrderedAsync(targetIds);
        return plants.Take(take).ToList();
    }

    public Task<bool> ExistsAsync(int id) => _cayDal.ExistsAsync(id);
}
