// === TẦNG TRÌNH BÀY (UI / CONTROLLER) CHO DANH SÁCH CÂY YÊU THÍCH ===
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DuocLieuMVC.BLL;
using DuocLieuMVC.Services;
using DuocLieuMVC.ViewModels;

namespace DuocLieuMVC.Controllers;

// Chỉ tài khoản đã đăng nhập được xem hoặc thay đổi danh sách trong phiên hiện tại.
[Authorize]
[Route("YeuThich")]
public class YeuThichController : Controller
{
    // Tham chiếu Tầng nghiệp vụ Cây dược liệu
    private readonly ICayDuocLieuBll _bll;

    // Khởi tạo controller với BLL được tiêm qua Dependency Injection
    public YeuThichController(ICayDuocLieuBll bll) => _bll = bll;

    // === Hiển thị danh sách yêu thích ===
    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        // Đọc danh sách mã cây yêu thích từ Session
        var ids = FavoritePlantSession.ReadIds(HttpContext.Session);
        if (ids.Count == 0)
        {
            return View(new FavoritePlantsVm());
        }

        // Gọi Tầng nghiệp vụ lấy danh sách cây theo đúng thứ tự người dùng đã lưu
        var orderedPlants = await _bll.GetByIdsOrderedAsync(ids);

        // Nếu có cây trong Session đã bị xóa khỏi CSDL thì đồng bộ lại Session và thông báo người dùng
        if (orderedPlants.Count != ids.Count)
        {
            FavoritePlantSession.WriteIds(
                HttpContext.Session,
                orderedPlants.Select(item => item.MaCay).ToList());
            TempData["Error"] = "Một số cây yêu thích không còn trong danh mục nên đã được loại bỏ.";
        }

        return View(new FavoritePlantsVm { Items = orderedPlants });
    }

    // === Thêm / bỏ một cây yêu thích ===
    [HttpPost("Toggle/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(int id, string? returnUrl)
    {
        // Kiểm tra cây dược liệu có tồn tại trong cơ sở dữ liệu thông qua BLL
        if (!await _bll.ExistsAsync(id))
        {
            return NotFound();
        }

        var ids = FavoritePlantSession.ReadIds(HttpContext.Session);
        if (ids.Remove(id))
        {
            FavoritePlantSession.WriteIds(HttpContext.Session, ids);
            TempData["Success"] = "Đã xóa cây khỏi mục yêu thích.";
        }
        else
        {
            ids.Insert(0, id);
            FavoritePlantSession.WriteIds(HttpContext.Session, ids);
            TempData["Success"] = "Đã lưu cây vào mục yêu thích.";
        }

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }

        return RedirectToAction(nameof(Index));
    }

    // === Xóa toàn bộ danh sách yêu thích ===
    [HttpPost("Remove/{id:int}")]
    [ValidateAntiForgeryToken]
    public IActionResult Remove(int id)
    {
        var ids = FavoritePlantSession.ReadIds(HttpContext.Session);
        if (ids.Remove(id))
        {
            FavoritePlantSession.WriteIds(HttpContext.Session, ids);
            TempData["Success"] = "Đã xóa cây khỏi mục yêu thích.";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("Clear")]
    [ValidateAntiForgeryToken]
    public IActionResult Clear()
    {
        FavoritePlantSession.WriteIds(HttpContext.Session, new List<int>());
        TempData["Success"] = "Đã xóa toàn bộ cây khỏi mục yêu thích.";
        return RedirectToAction(nameof(Index));
    }
}
