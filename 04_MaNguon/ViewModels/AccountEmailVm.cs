using System.ComponentModel.DataAnnotations;

namespace DuocLieuMVC.ViewModels;

public sealed class AccountEmailRequestVm
{
    [Required, EmailAddress, StringLength(254)]
    public string Email { get; set; } = "";

}

public class AccountEmailTokenVm
{
    [Required, StringLength(450)]
    public string UserId { get; set; } = "";

    [Required, StringLength(4096)]
    public string Token { get; set; } = "";
}

public sealed class ResetPasswordVm : AccountEmailTokenVm
{
    [Required, StringLength(100, MinimumLength = 8), DataType(DataType.Password)]
    public string Password { get; set; } = "";

    [Required, Compare(nameof(Password), ErrorMessage = "Mật khẩu nhập lại chưa khớp."), DataType(DataType.Password)]
    public string ConfirmPassword { get; set; } = "";
}
