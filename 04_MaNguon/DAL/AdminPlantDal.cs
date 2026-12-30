using DuocLieuMVC.Data.DatabaseFirst;
using DuocLieuMVC.Models.DatabaseFirst;
using Microsoft.EntityFrameworkCore;

namespace DuocLieuMVC.DAL;

public sealed class AdminPlantDal(DuocLieuDbContext _db)
{
    public async Task<List<CayDuocLieu>> SearchAsync(string? q, int? maNhom)
    {
        // Tạo truy vấn gốc nạp kèm nhóm cây và danh sách ảnh.
        var query = _db.CayDuocLieus
            .AsNoTracking()
            .Include(cay => cay.MaNhomNavigation)
            .Include(cay => cay.AnhCays)
            .AsQueryable();

        // Lọc theo từ khóa tìm kiếm trên tên cây hoặc tên khoa học.
        if (!string.IsNullOrWhiteSpace(q))
        {
            var tuKhoa = q.Trim();
            query = query.Where(cay =>
                cay.TenCay.Contains(tuKhoa) ||
                (cay.TenKhoaHoc != null && cay.TenKhoaHoc.Contains(tuKhoa)));
        }

        // Lọc theo nhóm cây nếu người dùng đã chọn nhóm cụ thể.
        if (maNhom is > 0)
        {
            query = query.Where(cay => cay.MaNhom == maNhom.Value);
        }
        return await query.OrderBy(cay => cay.TenCay).ToListAsync();
    }

    public Task<CayDuocLieu?> FindAsync(int id) =>
        _db.CayDuocLieus.Include(c => c.AnhCays).FirstOrDefaultAsync(c => c.MaCay == id);

    public Task<bool> GroupExistsAsync(int? id) => _db.NhomCays.AnyAsync(x => x.MaNhom == id);
    public Task<bool> ScientificNameExistsAsync(string name, int id) =>
        _db.CayDuocLieus.AnyAsync(x => x.TenKhoaHoc == name && x.MaCay != id);

    public async Task SaveAsync(CayDuocLieu plant, string? imageUrl, bool create)
    {
        // Gỡ cờ ảnh đại diện cũ trước khi thêm ảnh mới để giữ chỉ mục duy nhất.
        await using var transaction = await _db.Database.BeginTransactionAsync();
        if (create) _db.CayDuocLieus.Add(plant);
        if (imageUrl != null)
        {
            foreach (var old in plant.AnhCays.Where(x => x.LaAnhDaiDien))
                old.LaAnhDaiDien = false;
            await _db.SaveChangesAsync();
            plant.AnhCays.Add(new AnhCay { DuongDan = imageUrl, LaAnhDaiDien = true, MoTaAnh = $"Ảnh cây {plant.TenCay}" });
        }
        await _db.SaveChangesAsync();
        await transaction.CommitAsync();
    }

    public async Task<(string Name, List<string> Files, bool HasRelations)?> DeleteAsync(int id)
    {
        // Nạp bản ghi cây kèm toàn bộ các bảng phụ thuộc bằng truy vấn tách (AsSplitQuery).
        var cay = await _db.CayDuocLieus
            .Include(item => item.AnhCays)
            .Include(item => item.CayVungTrongs)
            .Include(item => item.CongDungCays)
            .Include(item => item.QuyTrinhCanhTacs)
            .Include(item => item.ThanhPhanBaiThuocs)
            .AsSplitQuery()
            .FirstOrDefaultAsync(item => item.MaCay == id);
        if (cay is null) return null;
        if (cay.CayVungTrongs.Count > 0 || cay.CongDungCays.Count > 0
            || cay.QuyTrinhCanhTacs.Count > 0 || cay.ThanhPhanBaiThuocs.Count > 0)
            return (cay.TenCay, [], true);

        var files = cay.AnhCays.Select(x => x.DuongDan).ToList();
        _db.AnhCays.RemoveRange(cay.AnhCays);
        _db.CayDuocLieus.Remove(cay);
        await _db.SaveChangesAsync();
        return (cay.TenCay, files, false);
    }
}
