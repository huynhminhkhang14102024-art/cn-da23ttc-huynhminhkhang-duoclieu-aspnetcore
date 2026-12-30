using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using DuocLieuMVC.BLL;
using DuocLieuMVC.Services;
using DuocLieuMVC.ViewModels;

namespace DuocLieuMVC.Controllers;

// Controller quản lý xác thực tài khoản: đăng nhập, đăng ký, đăng xuất, đổi mật khẩu và từ chối truy cập
public class AccountController(AccountBll accounts) : Controller
{
    // === Đăng nhập ===

    // Hiển thị trang đăng nhập; nếu người dùng đã đăng nhập thì chuyển hướng theo vai trò
    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        // Kiểm tra xem người dùng hiện tại đã được xác thực hay chưa
        if (User.Identity?.IsAuthenticated == true)
        {
            if (Url.IsLocalUrl(returnUrl)) return LocalRedirect(returnUrl!);
            if (User.IsInRole("Admin"))
            {
                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
            }

            // Người dùng thông thường được chuyển về trang chủ
            return RedirectToAction("Index", "Home", new { area = "" });
        }

        // Trả về biểu mẫu đăng nhập kèm đường dẫn chuyển hướng ban đầu (nếu có)
        return View(new LoginVm { ReturnUrl = returnUrl });
    }

    // Xử lý dữ liệu gửi lên từ biểu mẫu đăng nhập
    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginVm model)
    {
        // Nếu dữ liệu đầu vào không hợp lệ theo DataAnnotations thì hiển thị lại form kèm lỗi
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var (result, admin) = await accounts.LoginAsync(model);
        if (result.Succeeded)
        {
            if (Url.IsLocalUrl(model.ReturnUrl)) return LocalRedirect(model.ReturnUrl!);
            return admin ? RedirectToAction("Index", "Dashboard", new { area = "Admin" })
                : RedirectToAction("Index", "Home", new { area = "" });
        }
        if (result.IsLockedOut)
        {
            ModelState.AddModelError("", "Tài khoản đã tạm khóa. Hãy thử lại sau 10 phút.");
            return View(model);
        }
        // Thông báo chung để tránh lộ tài khoản tồn tại hay không.
        ModelState.AddModelError("", "Email hoặc mật khẩu không chính xác.");
        return View(model);
    }

    // === Đăng ký tài khoản ===

    // Hiển thị trang đăng ký tài khoản người dùng mới
    [AllowAnonymous]
    [HttpGet]
    public IActionResult Register() => View(new RegisterVm());

    // Xử lý tạo tài khoản mới và gán vai trò mặc định "User"
    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterVm model)
    {
        // Kiểm tra tính hợp lệ của biểu mẫu đăng ký trước khi xử lý
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await accounts.RegisterAsync(model);
        if (!result.Succeeded)
        {
            // Gom toàn bộ lỗi từ Identity (ví dụ: trùng email, mật khẩu yếu) vào ModelState
            foreach (var e in result.Errors)
            {
                ModelState.AddModelError("", e.Description);
            }

            return View(model);
        }

        // Lưu thông báo thành công và email vừa đăng ký vào TempData để hiển thị sau khi redirect
        TempData["Success"] = "Bạn đã tạo tài khoản thành công!";
        TempData["RegisteredEmail"] = model.Email.Trim();

        // Chuyển hướng theo mẫu Post-Redirect-Get về lại trang Register
        return RedirectToAction("Register", new { area = "" });
    }

    // === Đăng xuất ===

    // Đăng xuất tài khoản hiện tại và xóa toàn bộ dữ liệu phiên làm việc (Session)
    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        // Hủy cookie xác thực của Identity
        await accounts.LogoutAsync();

        // Xóa sạch dữ liệu lưu trong Session của phiên hiện tại
        HttpContext.Session.Clear();

        // Điều hướng người dùng về trang chủ
        return RedirectToAction("Index", "Home", new { area = "" });
    }

    // === Đổi mật khẩu ===

    // Hiển thị trang đổi mật khẩu cho người dùng đã đăng nhập
    [Authorize]
    [HttpGet]
    public IActionResult ChangePassword() => View(new ChangePasswordVm());

    // Xử lý thay đổi mật khẩu cho tài khoản hiện tại
    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordVm model)
    {
        // Kiểm tra dữ liệu hợp lệ trên biểu mẫu đổi mật khẩu
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Lấy thông tin tài khoản hiện tại; nếu không xác định được thì yêu cầu đăng nhập lại
        var result = await accounts.ChangePasswordAsync(User, model);
        if (result is null)
        {
            return Challenge();
        }

        // Thực hiện kiểm tra mật khẩu cũ và cập nhật mật khẩu mới
        if (!result.Succeeded)
        {
            // Đưa các lỗi trả về từ Identity vào ModelState để hiển thị cho người dùng
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            return View(model);
        }

        // Lưu thông báo đổi mật khẩu thành công và chuyển hướng về trang chủ
        TempData["Success"] = "Đổi mật khẩu thành công.";
        return RedirectToAction("Index", "Home", new { area = "" });
    }

    // === Từ chối truy cập ===

    // Hiển thị trang thông báo không có quyền truy cập tài nguyên yêu cầu
    [AllowAnonymous]
    [HttpGet]
    public IActionResult AccessDenied() => View();
}
