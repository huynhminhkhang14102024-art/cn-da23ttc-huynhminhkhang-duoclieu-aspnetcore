// === TẦNG DỮ LIỆU (DAL) CHO CÔNG DỤNG CÂY VÀ CÂY DƯỢC LIỆU ===
using DuocLieuMVC.Data.DatabaseFirst;
using DuocLieuMVC.Models.DatabaseFirst;
using Microsoft.EntityFrameworkCore;

namespace DuocLieuMVC.DAL;

// Giao diện Tầng dữ liệu cho bảng CongDungCay
public interface ICongDungDal
{
    // Lấy danh sách công dụng kèm JOIN Cây dược liệu, Nhóm cây, Ảnh cây và Bệnh
    Task<List<CongDungCay>> GetAllWithDetailsAsync(string? keyword, int? maBenh = null);
}

// Cài đặt Tầng dữ liệu cho Công dụng cây
public sealed class CongDungDal : ICongDungDal
{
    private readonly DuocLieuDbContext _db;

    public CongDungDal(DuocLieuDbContext db) => _db = db;

    public async Task<List<CongDungCay>> GetAllWithDetailsAsync(string? keyword, int? maBenh = null)
    {
        var query = _db.CongDungCays.AsNoTracking()
            .AsSplitQuery()
            .Include(cd => cd.MaCayNavigation).ThenInclude(c => c.AnhCays)
            .Include(cd => cd.MaCayNavigation).ThenInclude(c => c.MaNhomNavigation)
            .Include(cd => cd.MaBenhNavigation)
            .AsQueryable();

        if (maBenh.HasValue) query = query.Where(cd => cd.MaBenh == maBenh.Value);

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var term = keyword.Trim();
            query = query.Where(cd =>
                cd.CongDung.Contains(term) ||
                (cd.LuuY != null && cd.LuuY.Contains(term)) ||
                (cd.NguonThamKhao != null && cd.NguonThamKhao.Contains(term)) ||
                cd.MaCayNavigation.TenCay.Contains(term) ||
                (cd.MaCayNavigation.TenKhoaHoc != null && cd.MaCayNavigation.TenKhoaHoc.Contains(term)) ||
                (cd.MaCayNavigation.BoPhanDung != null && cd.MaCayNavigation.BoPhanDung.Contains(term)) ||
                cd.MaBenhNavigation.TenBenh.Contains(term));
        }

        return await query
            .OrderBy(cd => cd.MaCayNavigation.TenCay)
            .ThenBy(cd => cd.MaBenhNavigation.TenBenh)
            .ToListAsync();
    }
}

// Giao diện Tầng dữ liệu cho bảng CayDuocLieu và NhomCay
public interface ICayDuocLieuDal
{
    Task<int> CountAllAsync();
    Task<List<string>> GetPopularNamesAsync(int take);
    Task<List<CayDuocLieu>> GetLatestPlantsAsync(int take);
    Task<List<NhomCay>> GetAllGroupsAsync();
    Task<Dictionary<int, int>> GetPlantCountsByGroupAsync();
    Task<(List<CayDuocLieu> Items, int Total)> SearchPagedAsync(string? keyword, int? maNhom, string sort, int page, int pageSize);
    Task<CayDuocLieu?> GetDetailByIdAsync(int id);
    Task<List<CayDuocLieu>> GetByIdsAsync(IReadOnlyCollection<int> ids);
    Task<bool> ExistsAsync(int id);
}

// Cài đặt Tầng dữ liệu cho Cây dược liệu
public sealed class CayDuocLieuDal : ICayDuocLieuDal
{
    private readonly DuocLieuDbContext _db;

    public CayDuocLieuDal(DuocLieuDbContext db) => _db = db;

    public Task<int> CountAllAsync() => _db.CayDuocLieus.CountAsync();

    public Task<List<string>> GetPopularNamesAsync(int take) =>
        _db.CayDuocLieus.AsNoTracking()
            .OrderBy(c => c.TenCay)
            .Select(c => c.TenCay)
            .Take(take)
            .ToListAsync();

    public Task<List<CayDuocLieu>> GetLatestPlantsAsync(int take) =>
        _db.CayDuocLieus.AsNoTracking()
            .Include(c => c.MaNhomNavigation)
            .Include(c => c.AnhCays)
            .OrderByDescending(c => c.NgayCapNhat ?? c.NgayTao)
            .ThenBy(c => c.TenCay)
            .Take(take)
            .ToListAsync();

    public Task<List<NhomCay>> GetAllGroupsAsync() =>
        _db.NhomCays.AsNoTracking().OrderBy(n => n.TenNhom).ToListAsync();

    public Task<Dictionary<int, int>> GetPlantCountsByGroupAsync() =>
        _db.CayDuocLieus.AsNoTracking()
            .GroupBy(c => c.MaNhom)
            .Select(g => new { g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Count);

    public async Task<(List<CayDuocLieu> Items, int Total)> SearchPagedAsync(
        string? keyword, int? maNhom, string sort, int page, int pageSize)
    {
        var query = _db.CayDuocLieus.AsNoTracking()
            .Include(c => c.MaNhomNavigation)
            .Include(c => c.AnhCays)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var term = keyword.Trim();
            query = query.Where(c =>
                c.TenCay.Contains(term) ||
                (c.TenKhoaHoc != null && c.TenKhoaHoc.Contains(term)) ||
                (c.BoPhanDung != null && c.BoPhanDung.Contains(term)) ||
                (c.MoTa != null && c.MoTa.Contains(term)) ||
                (c.Than != null && c.Than.Contains(term)) ||
                (c.La != null && c.La.Contains(term)) ||
                (c.Hoa != null && c.Hoa.Contains(term)) ||
                (c.Qua != null && c.Qua.Contains(term)) ||
                (c.Re != null && c.Re.Contains(term)) ||
                (c.Canh != null && c.Canh.Contains(term)) ||
                (c.NguonThamKhao != null && c.NguonThamKhao.Contains(term)) ||
                c.CongDungCays.Any(cd => cd.CongDung.Contains(term) || cd.MaBenhNavigation.TenBenh.Contains(term)));
        }

        if (maNhom is > 0)
            query = query.Where(c => c.MaNhom == maNhom.Value);

        var total = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(total / (double)pageSize);
        var safePage = totalPages == 0 ? 1 : Math.Clamp(page, 1, totalPages);

        var ordered = sort == "za"
            ? query.OrderByDescending(c => c.TenCay).ThenBy(c => c.MaCay)
            : query.OrderBy(c => c.TenCay).ThenBy(c => c.MaCay);

        var items = await ordered
            .Skip((safePage - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, total);
    }

    public Task<CayDuocLieu?> GetDetailByIdAsync(int id) =>
        _db.CayDuocLieus.AsNoTracking()
            .AsSplitQuery()
            .Include(c => c.MaNhomNavigation)
            .Include(c => c.AnhCays)
            .Include(c => c.CongDungCays).ThenInclude(cd => cd.MaBenhNavigation)
            .Include(c => c.CayVungTrongs).ThenInclude(cv => cv.MaVungNavigation)
            .Include(c => c.QuyTrinhCanhTacs)
            .Include(c => c.ThanhPhanBaiThuocs).ThenInclude(tp => tp.MaBaiThuocNavigation).ThenInclude(bt => bt.BaiThuocBenhs).ThenInclude(bb => bb.MaBenhNavigation)
            .FirstOrDefaultAsync(c => c.MaCay == id);

    public Task<List<CayDuocLieu>> GetByIdsAsync(IReadOnlyCollection<int> ids) =>
        _db.CayDuocLieus.AsNoTracking()
            .Include(c => c.MaNhomNavigation)
            .Include(c => c.AnhCays)
            .Where(c => ids.Contains(c.MaCay))
            .ToListAsync();

    public Task<bool> ExistsAsync(int id) => _db.CayDuocLieus.AnyAsync(c => c.MaCay == id);
}
