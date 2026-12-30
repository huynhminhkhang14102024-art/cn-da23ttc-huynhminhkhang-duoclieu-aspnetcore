// === TẦNG TRÌNH BÀY (UI / CONTROLLER) CHO DANH MỤC VÀ CHI TIẾT CÂY DƯỢC LIỆU ===
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DuocLieuMVC.BLL;
using DuocLieuMVC.Services;

namespace DuocLieuMVC.Controllers;

// Controller công khai phục vụ tra cứu danh sách và xem chi tiết cây dược liệu thông qua Tầng nghiệp vụ (BLL)
[AllowAnonymous]
public class CayDuocLieuController : Controller
{
    // Tham chiếu Tầng nghiệp vụ Cây dược liệu
    private readonly ICayDuocLieuBll _bll;

    // Khởi tạo controller với BLL được tiêm tự động qua Dependency Injection
    public CayDuocLieuController(ICayDuocLieuBll bll) => _bll = bll;

    [HttpGet("/Plants")]
    public IActionResult LegacyCatalog(string? q, int? maNhom) =>
        RedirectToAction(nameof(Index), new { q, maNhom });

    // === Danh sách cây dược liệu (lọc, tìm kiếm, sắp xếp, phân trang) ===
    public async Task<IActionResult> Index(string? q, int? maNhom, string? sort = "az", int page = 1)
    {
        // Chuẩn hóa tham số sắp xếp
        var normalizedSort = sort is "za" ? "za" : "az";

        // Đọc danh sách mã cây yêu thích từ Session
        ViewBag.FavoritePlantIds = User.Identity?.IsAuthenticated == true
            ? FavoritePlantSession.ReadIds(HttpContext.Session).ToHashSet()
            : new HashSet<int>();

        // Gọi Tầng nghiệp vụ truy vấn danh sách cây phân trang kèm thống kê nhóm cây
        var result = await _bll.GetCatalogPageAsync(q, maNhom, normalizedSort, page, pageSize: 6);

        // Truyền các tham số lọc, phân trang và dữ liệu thống kê nhóm cây sang View
        ViewBag.Query = q;
        ViewBag.MaNhom = maNhom;
        ViewBag.Sort = normalizedSort;
        ViewBag.Page = result.Page;
        ViewBag.TotalPages = result.TotalPages;
        ViewBag.Total = result.Total;
        ViewBag.Groups = result.Groups;
        ViewBag.AllPlantCount = result.AllPlantCount;
        ViewBag.GroupCounts = result.GroupCounts;

        return View(result.Items);
    }

    // === Chi tiết cây dược liệu & lịch sử xem gần đây ===
    public async Task<IActionResult> Details(int id)
    {
        // Gọi Tầng nghiệp vụ tải đầy đủ chi tiết cây dược liệu cùng mọi liên kết từ SQL Server
        var cay = await _bll.GetDetailAsync(id);
        if (cay is null)
        {
            return NotFound();
        }

        // Xác định cây hiện tại có nằm trong danh sách yêu thích hay không
        ViewBag.IsFavorite = User.Identity?.IsAuthenticated == true
            && FavoritePlantSession.ReadIds(HttpContext.Session).Contains(id);

        // Đọc danh sách mã cây đã xem gần đây từ Session (định dạng JSON)
        const string sessionKey = "recentSqlPlantIds";
        var recentIds = new List<int>();
        var json = HttpContext.Session.GetString(sessionKey);
        if (!string.IsNullOrEmpty(json))
        {
            try
            {
                recentIds = JsonSerializer.Deserialize<List<int>>(json) ?? new List<int>();
            }
            catch (JsonException)
            {
                HttpContext.Session.Remove(sessionKey);
            }
        }

        // Đưa mã cây vừa xem lên đầu danh sách và giữ lại tối đa 5 cây gần nhất
        recentIds.Remove(id);
        recentIds.Insert(0, id);
        recentIds = recentIds.Take(5).ToList();
        HttpContext.Session.SetString(sessionKey, JsonSerializer.Serialize(recentIds));

        // Gọi Tầng nghiệp vụ lấy tối đa 4 cây khác đã xem gần đây để hiển thị gợi ý
        ViewBag.Recent = await _bll.GetRecentExcludingAsync(recentIds, id, take: 4);

        return View(cay);
    }
}
