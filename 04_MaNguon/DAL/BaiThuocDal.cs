// === KHÔNG GIAN TÊN TẦNG DỮ LIỆU (DAL - DATA ACCESS LAYER) ===
using DuocLieuMVC.Data.DatabaseFirst;
using DuocLieuMVC.Models.DatabaseFirst;
using Microsoft.EntityFrameworkCore;

namespace DuocLieuMVC.DAL;

// Giao diện Tầng dữ liệu cho thực thể Bài thuốc (truy vấn SQL Server qua EF Core)
public interface IBaiThuocDal
{
    // Lấy danh sách bài thuốc kèm liên kết Thành phần -> Cây dược liệu, Bệnh và Tác dụng phụ
    Task<List<BaiThuoc>> GetAllWithDetailsAsync(string? keyword);

    // Lấy chi tiết một bài thuốc theo mã kèm toàn bộ bảng liên quan
    Task<BaiThuoc?> GetByIdWithDetailsAsync(int id);

    // Đếm tổng số bài thuốc trong cơ sở dữ liệu
    Task<int> CountAsync();

}

// Cài đặt Tầng dữ liệu cho Bài thuốc: thực hiện các câu lệnh JOIN nhiều bảng từ SQL Server
public sealed class BaiThuocDal : IBaiThuocDal
{
    private readonly DuocLieuDbContext _db;

    public BaiThuocDal(DuocLieuDbContext db) => _db = db;

    public async Task<List<BaiThuoc>> GetAllWithDetailsAsync(string? keyword)
    {
        // Khởi tạo truy vấn JOIN: BaiThuoc <-> ThanhPhanBaiThuoc <-> CayDuocLieu, BaiThuocBenh <-> Benh, BaiThuocTacDungPhu <-> TacDungPhu
        var query = _db.BaiThuocs.AsNoTracking()
            .AsSplitQuery()
            .Include(bt => bt.ThanhPhanBaiThuocs).ThenInclude(tp => tp.MaCayNavigation)
            .Include(bt => bt.BaiThuocBenhs).ThenInclude(bb => bb.MaBenhNavigation)
            .Include(bt => bt.BaiThuocTacDungPhus).ThenInclude(td => td.MaTDPNavigation)
            .AsQueryable();

        // Lọc theo từ khóa trên tên bài thuốc, cách dùng, cách bào chế, cây thành phần, bệnh hoặc tác dụng phụ
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var term = keyword.Trim();
            query = query.Where(bt =>
                bt.TenBaiThuoc.Contains(term) ||
                (bt.CachDung != null && bt.CachDung.Contains(term)) ||
                (bt.CachBaoChe != null && bt.CachBaoChe.Contains(term)) ||
                (bt.LieuLuongDung != null && bt.LieuLuongDung.Contains(term)) ||
                bt.ThanhPhanBaiThuocs.Any(tp => tp.MaCayNavigation.TenCay.Contains(term) || tp.BoPhanDung.Contains(term)) ||
                bt.BaiThuocBenhs.Any(bb => bb.MaBenhNavigation.TenBenh.Contains(term)) ||
                bt.BaiThuocTacDungPhus.Any(td => td.MaTDPNavigation.TenTDP.Contains(term)));
        }

        return await query.OrderBy(bt => bt.TenBaiThuoc).ToListAsync();
    }

    public async Task<BaiThuoc?> GetByIdWithDetailsAsync(int id)
    {
        // Truy vấn đầy đủ 1 bài thuốc theo khóa chính MaBaiThuoc kèm tất cả bảng liên kết
        return await _db.BaiThuocs.AsNoTracking()
            .AsSplitQuery()
            .Include(bt => bt.ThanhPhanBaiThuocs).ThenInclude(tp => tp.MaCayNavigation).ThenInclude(c => c.AnhCays)
            .Include(bt => bt.BaiThuocBenhs).ThenInclude(bb => bb.MaBenhNavigation)
            .Include(bt => bt.BaiThuocTacDungPhus).ThenInclude(td => td.MaTDPNavigation)
            .FirstOrDefaultAsync(bt => bt.MaBaiThuoc == id);
    }

    public Task<int> CountAsync() => _db.BaiThuocs.CountAsync();

}
