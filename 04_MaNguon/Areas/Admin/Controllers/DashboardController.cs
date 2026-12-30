using DuocLieuMVC.BLL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DuocLieuMVC.Areas.Admin.Controllers;

// Controller phụ trách trang tổng quan (Dashboard) trong khu vực quản trị Admin.
[Area("Admin")]
[Authorize(Roles = "Admin")]
public class DashboardController(AdminDashboardBll dashboard) : Controller
{
    public async Task<IActionResult> Index()
    {
        var (counts, recent) = await dashboard.GetAsync();
        ViewBag.Counts = counts;
        return View(recent);
    }
}
