// === TẦNG TRÌNH BÀY (UI / CONTROLLER) CHO TRANG CHỦ VÀ GIỚI THIỆU ===
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DuocLieuMVC.BLL;
using DuocLieuMVC.Services;

namespace DuocLieuMVC.Controllers;

// Controller công khai xử lý trang chủ, trang giới thiệu và trang báo lỗi thông qua Tầng nghiệp vụ (BLL)
[AllowAnonymous]
public class HomeController : Controller
{
    // Tham chiếu Tầng nghiệp vụ tổng hợp cho Cây dược liệu & số liệu toàn hệ thống
    private readonly ICayDuocLieuBll _bll;

    // Khởi tạo controller với BLL được tiêm qua Dependency Injection
    public HomeController(ICayDuocLieuBll bll) => _bll = bll;

    // === Trang chủ ===
    // Tải các chỉ số thống kê thực tế từ SQL Server, bài thuốc tiêu biểu và 6 cây dược liệu mới cập nhật nhất
    public async Task<IActionResult> Index()
    {
        // Đọc danh sách mã cây yêu thích từ Session để đồng bộ nút yêu thích trên trang chủ
        ViewBag.FavoritePlantIds = User.Identity?.IsAuthenticated == true
            ? FavoritePlantSession.ReadIds(HttpContext.Session).ToHashSet()
            : new HashSet<int>();

        // Gọi Tầng nghiệp vụ lấy toàn bộ số liệu tổng quan và danh sách hiển thị
        var data = await _bll.GetHomePageDataAsync();

        ViewBag.PlantCount = data.PlantCount;
        ViewBag.PopularPlants = data.PopularPlants;
        ViewBag.RemedyCount = data.RemedyCount;
        ViewBag.DiseaseCount = data.DiseaseCount;
        ViewBag.RegionCount = data.RegionCount;

        return View(data.LatestPlants);
    }

    // === Trang giới thiệu ===
    // Hiển thị trang giới thiệu hệ thống kèm số liệu thống kê thực tế truy vấn từ SQL Server (không hardcode)
    public async Task<IActionResult> About()
    {
        var stats = await _bll.GetAboutStatsAsync();
        return View(stats);
    }

    // === Trang báo lỗi ===
    // Hiển thị trang thông báo lỗi chung của hệ thống
    public IActionResult Error() => View();
}
