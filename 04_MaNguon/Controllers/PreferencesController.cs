using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DuocLieuMVC.Controllers;

// Controller xử lý các tùy chọn lưu trữ phía trình duyệt của người dùng (ví dụ: chấp nhận thông báo cookie)
[AllowAnonymous]
public class PreferencesController : Controller
{
    // === Chấp nhận thông báo Cookie ===

    // Lưu cookie xác nhận người dùng đã đồng ý thông báo cookie trong 6 tháng rồi quay lại trang trước
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult AcceptCookies(string? returnUrl)
    {
        // Ghi cookie thiết yếu đánh dấu đã chấp nhận thông báo cookie với cấu hình bảo mật chuẩn
        Response.Cookies.Append("DuocLieu.CookieNotice", "accepted", new CookieOptions
        {
            Expires = DateTimeOffset.UtcNow.AddMonths(6),
            HttpOnly = true,
            IsEssential = true,
            SameSite = SameSiteMode.Lax,
            Secure = Request.IsHttps
        });

        // Chuyển hướng an toàn về đường dẫn nội bộ (chống Open Redirect); nếu không hợp lệ thì về trang chủ
        return !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl)
            ? LocalRedirect(returnUrl)
            : RedirectToAction("Index", "Home", new { area = "" });
    }
}
