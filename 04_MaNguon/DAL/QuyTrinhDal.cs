// === TẦNG DỮ LIỆU (DAL) CHO THỰC THỂ QUY TRÌNH CANH TÁC ===
using DuocLieuMVC.Data.DatabaseFirst;
using DuocLieuMVC.Models.DatabaseFirst;
using Microsoft.EntityFrameworkCore;

namespace DuocLieuMVC.DAL;

// Giao diện Tầng dữ liệu cho bảng QuyTrinhCanhTac gắn với CayDuocLieu
public interface IQuyTrinhDal
{
    // Lấy đầy đủ danh sách quy trình canh tác (kèm thông tin cây dược liệu và ảnh đại diện)
    Task<List<QuyTrinhCanhTac>> GetAllWithPlantAsync(string? keyword, int? maCay = null);

    // Lấy chi tiết một quy trình canh tác theo mã
    Task<QuyTrinhCanhTac?> GetByIdWithPlantAsync(int id);

    // Đếm tổng số quy trình canh tác trong cơ sở dữ liệu
    Task<int> CountAsync();

    // Lấy danh sách cây dược liệu đã có quy trình canh tác để phục vụ bộ lọc
    Task<List<(int PlantId, string PlantName)>> GetPlantsWithProcessesAsync();
}

// Cài đặt Tầng dữ liệu cho Quy trình canh tác: thực hiện JOIN QuyTrinhCanhTac <-> CayDuocLieu <-> AnhCay
public sealed class QuyTrinhDal : IQuyTrinhDal
{
    private readonly DuocLieuDbContext _db;

    public QuyTrinhDal(DuocLieuDbContext db) => _db = db;

    public async Task<List<QuyTrinhCanhTac>> GetAllWithPlantAsync(string? keyword, int? maCay = null)
    {
        var query = _db.QuyTrinhCanhTacs.AsNoTracking()
            .AsSplitQuery()
            .Include(q => q.MaCayNavigation).ThenInclude(c => c.AnhCays)
            .Include(q => q.MaCayNavigation).ThenInclude(c => c.MaNhomNavigation)
            .AsQueryable();

        // Lọc theo mã cây cụ thể nếu có yêu cầu (ví dụ xem riêng quy trình trồng cây Atiso)
        if (maCay is > 0)
            query = query.Where(q => q.MaCay == maCay.Value);

        // Lọc theo từ khóa trên tên cây, tên quy trình, mục đích và nội dung các giai đoạn trồng/chăm sóc/thu hái
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var term = keyword.Trim();
            query = query.Where(q =>
                q.TenQuyTrinh.Contains(term) ||
                q.MaCayNavigation.TenCay.Contains(term) ||
                (q.MaCayNavigation.TenKhoaHoc != null && q.MaCayNavigation.TenKhoaHoc.Contains(term)) ||
                (q.MucDichSuDung != null && q.MucDichSuDung.Contains(term)) ||
                (q.QuyTrinhTrong != null && q.QuyTrinhTrong.Contains(term)) ||
                (q.ChamSoc != null && q.ChamSoc.Contains(term)) ||
                (q.ThuHai != null && q.ThuHai.Contains(term)) ||
                (q.GhiChu != null && q.GhiChu.Contains(term)) ||
                (q.NguonThamKhao != null && q.NguonThamKhao.Contains(term)));
        }

        return await query
            .OrderBy(q => q.MaCayNavigation.TenCay)
            .ThenBy(q => q.TenQuyTrinh)
            .ToListAsync();
    }

    public async Task<QuyTrinhCanhTac?> GetByIdWithPlantAsync(int id)
    {
        return await _db.QuyTrinhCanhTacs.AsNoTracking()
            .AsSplitQuery()
            .Include(q => q.MaCayNavigation).ThenInclude(c => c.AnhCays)
            .Include(q => q.MaCayNavigation).ThenInclude(c => c.MaNhomNavigation)
            .FirstOrDefaultAsync(q => q.MaQuyTrinh == id);
    }

    public Task<int> CountAsync() => _db.QuyTrinhCanhTacs.CountAsync();

    public async Task<List<(int PlantId, string PlantName)>> GetPlantsWithProcessesAsync()
    {
        var list = await _db.QuyTrinhCanhTacs.AsNoTracking()
            .Select(q => new { q.MaCay, q.MaCayNavigation.TenCay })
            .Distinct()
            .OrderBy(x => x.TenCay)
            .ToListAsync();

        return list.Select(x => (x.MaCay, x.TenCay)).ToList();
    }
}
