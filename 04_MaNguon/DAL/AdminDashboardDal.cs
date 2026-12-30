using DuocLieuMVC.Data.DatabaseFirst;
using Microsoft.EntityFrameworkCore;

namespace DuocLieuMVC.DAL;

public sealed class AdminDashboardDal(DuocLieuDbContext db)
{
    // Đếm theo từng bảng gốc để số liệu không tăng theo số dòng liên kết.
    public async Task<DashboardCounts> CountAsync() => new(
        await db.NhomCays.CountAsync(),
        await db.CayDuocLieus.CountAsync(),
        await db.Benhs.CountAsync(),
        await db.BaiThuocs.CountAsync(),
        await db.CongDungCays.CountAsync(),
        await db.VungTrongs.CountAsync(),
        await db.QuyTrinhCanhTacs.CountAsync(),
        await db.TacDungPhus.CountAsync());
}

public sealed record DashboardCounts(
    int GroupCount,
    int PlantCount,
    int DiseaseCount,
    int RemedyCount,
    int UseCount,
    int RegionCount,
    int ProcessCount,
    int SideEffectCount);
