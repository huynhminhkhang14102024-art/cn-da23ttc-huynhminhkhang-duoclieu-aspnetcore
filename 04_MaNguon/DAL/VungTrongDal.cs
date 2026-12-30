// === TẦNG DỮ LIỆU (DAL) CHO THỰC THỂ VÙNG TRỒNG ===
using DuocLieuMVC.Data.DatabaseFirst;
using DuocLieuMVC.Models.DatabaseFirst;
using Microsoft.EntityFrameworkCore;

namespace DuocLieuMVC.DAL;

// Giao diện Tầng dữ liệu cho bảng VungTrong và liên kết CayVungTrong
public interface IVungTrongDal
{
    // Lấy danh sách vùng trồng kèm JOIN danh sách cây dược liệu đang canh tác tại từng vùng
    Task<List<VungTrong>> GetAllWithPlantsAsync(string? keyword);

    // Đếm tổng số vùng trồng trong cơ sở dữ liệu
    Task<int> CountAsync();
}

// Cài đặt Tầng dữ liệu cho Vùng trồng
public sealed class VungTrongDal : IVungTrongDal
{
    private readonly DuocLieuDbContext _db;

    public VungTrongDal(DuocLieuDbContext db) => _db = db;

    public async Task<List<VungTrong>> GetAllWithPlantsAsync(string? keyword)
    {
        var query = _db.VungTrongs.AsNoTracking()
            .AsSplitQuery()
            .Include(v => v.CayVungTrongs).ThenInclude(cv => cv.MaCayNavigation)
            .AsQueryable();

        // Lọc theo tên vùng, địa chỉ, quy mô, ghi chú hoặc tên cây dược liệu trồng tại vùng
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var term = keyword.Trim();
            query = query.Where(v =>
                v.TenVung.Contains(term) ||
                v.DiaChi.Contains(term) ||
                (v.QuyMo != null && v.QuyMo.Contains(term)) ||
                (v.GhiChu != null && v.GhiChu.Contains(term)) ||
                v.CayVungTrongs.Any(cv => cv.MaCayNavigation.TenCay.Contains(term)));
        }

        return await query.OrderBy(v => v.TenVung).ToListAsync();
    }

    public Task<int> CountAsync() => _db.VungTrongs.CountAsync();
}
