using DuocLieuMVC.BLL;
using DuocLieuMVC.Services;
using DuocLieuMVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.WebUtilities;
using System.Text;

namespace DuocLieuMVC.Controllers;

[AllowAnonymous]
[Route("Account/[action]")]
[AutoValidateAntiforgeryToken]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class AccountEmailController(
    AccountBll accounts,
    AccountEmailSender sender,
    ILogger<AccountEmailController> logger) : Controller
{
    [HttpGet]
    public IActionResult RequestLink() => sender.Enabled
        ? View(new AccountEmailRequestVm())
        : NotFound();

    [HttpPost]
    [EnableRateLimiting("account-email")]
    public async Task<IActionResult> RequestLink(AccountEmailRequestVm model, CancellationToken cancellationToken)
    {
        if (!sender.Enabled) return NotFound();
        if (!ModelState.IsValid) return View(model);

        if (await accounts.CreatePasswordResetActionAsync(model.Email) is { } emailAction)
        {
            var path = Url.Action(nameof(ResetPassword),
                new { userId = emailAction.UserId, token = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(emailAction.Token)) });
            if (path is not null)
            {
                try
                {
                    await sender.SendLinkAsync(emailAction.Address,
                        "Đặt lại mật khẩu — Thư viện Dược liệu",
                        path, cancellationToken);
                }
                catch (Exception exception) when (exception is System.Net.Mail.SmtpException or IOException or FormatException)
                {
                    logger.LogWarning("Không gửi được email tài khoản. Loại lỗi: {ErrorType}", exception.GetType().Name);
                }
            }
        }

        TempData["AccountEmailNotice"] = "Nếu địa chỉ email đã đăng ký, bạn sẽ nhận được hướng dẫn đặt lại mật khẩu.";
        return RedirectToAction(nameof(RequestLink));
    }

    [HttpGet]
    public IActionResult ResetPassword(AccountEmailTokenVm model)
    {
        if (!sender.Enabled) return NotFound();
        SetTokenHeaders();
        return View(new ResetPasswordVm { UserId = model.UserId, Token = model.Token });
    }

    [HttpPost]
    [EnableRateLimiting("account-email")]
    public async Task<IActionResult> ResetPassword(ResetPasswordVm model)
    {
        if (!sender.Enabled) return NotFound();
        SetTokenHeaders();
        if (!ModelState.IsValid) return View(model);

        if (DecodeToken(model.Token) is { } token
            && await accounts.ResetPasswordAsync(model.UserId, token, model.Password) is { } result)
        {
            if (result.Succeeded)
            {
                TempData["AccountEmailNotice"] = "Đã cập nhật mật khẩu. Bạn có thể đăng nhập lại.";
                return RedirectToAction("Login", "Account");
            }
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Code == "InvalidToken"
                    ? "Liên kết đặt lại mật khẩu không hợp lệ hoặc đã hết hạn."
                    : error.Description);
            }
        }
        else
        {
            ModelState.AddModelError("", "Liên kết đặt lại mật khẩu không hợp lệ hoặc đã hết hạn.");
        }
        return View(model);
    }

    private void SetTokenHeaders() => Response.Headers["Referrer-Policy"] = "no-referrer";

    private static string? DecodeToken(string value)
    {
        try { return Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(value)); }
        catch (FormatException) { return null; }
    }
}
