// === TẦNG DỮ LIỆU (DAL) CHO THỰC THỂ BỆNH ===
using DuocLieuMVC.Data.DatabaseFirst;
using DuocLieuMVC.Models.DatabaseFirst;
using Microsoft.EntityFrameworkCore;

namespace DuocLieuMVC.DAL;

// Giao diện Tầng dữ liệu cho bảng Benh và các liên kết điều trị
public interface IBenhDal
{
    // Lấy danh sách bệnh kèm JOIN sang Cây dược liệu (qua CongDungCay) và Bài thuốc (qua BaiThuocBenh)
    Task<List<Benh>> GetAllWithRelationsAsync(string? keyword, int? maBenh = null);

    // Đếm tổng số bệnh trong cơ sở dữ liệu
    Task<int> CountAsync();
}

// Cài đặt Tầng dữ liệu cho Bệnh: thực hiện JOIN Benh <-> CongDungCay <-> CayDuocLieu và Benh <-> BaiThuocBenh <-> BaiThuoc
public sealed class BenhDal : IBenhDal
{
    private readonly DuocLieuDbContext _db;

    public BenhDal(DuocLieuDbContext db) => _db = db;

    public async Task<List<Benh>> GetAllWithRelationsAsync(string? keyword, int? maBenh = null)
    {
        var query = _db.Benhs.AsNoTracking()
            .AsSplitQuery()
            .Include(b => b.CongDungCays).ThenInclude(cd => cd.MaCayNavigation)
            .Include(b => b.BaiThuocBenhs).ThenInclude(bb => bb.MaBaiThuocNavigation)
            .AsQueryable();

        // Lọc theo tên bệnh, triệu chứng, mô tả bệnh, tên cây hỗ trợ hoặc tên bài thuốc điều trị
        if (maBenh.HasValue) query = query.Where(b => b.MaBenh == maBenh.Value);

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var term = keyword.Trim();
            query = query.Where(b =>
                b.TenBenh.Contains(term) ||
                (b.TrieuChung != null && b.TrieuChung.Contains(term)) ||
                (b.MoTaBenh != null && b.MoTaBenh.Contains(term)) ||
                b.CongDungCays.Any(cd => cd.MaCayNavigation.TenCay.Contains(term)) ||
                b.BaiThuocBenhs.Any(bb => bb.MaBaiThuocNavigation.TenBaiThuoc.Contains(term)));
        }

        return await query.OrderBy(b => b.TenBenh).ToListAsync();
    }

    public Task<int> CountAsync() => _db.Benhs.CountAsync();
}
