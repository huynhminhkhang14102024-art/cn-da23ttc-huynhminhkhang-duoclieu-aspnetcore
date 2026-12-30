using DuocLieuMVC.DAL;
using DuocLieuMVC.Models.DatabaseFirst;

namespace DuocLieuMVC.BLL;

public sealed class AdminDashboardBll(AdminDashboardDal dashboard, ICayDuocLieuDal plants)
{
    public async Task<(DashboardCounts Counts, List<CayDuocLieu> Recent)> GetAsync()
    {
        var counts = await dashboard.CountAsync();
        return (counts, await plants.GetLatestPlantsAsync(6));
    }
}
