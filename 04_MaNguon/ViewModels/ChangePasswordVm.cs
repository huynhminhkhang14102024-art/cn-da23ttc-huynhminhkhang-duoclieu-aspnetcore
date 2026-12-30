using System.ComponentModel.DataAnnotations;

namespace DuocLieuMVC.ViewModels;

// ViewModel dùng cho biểu mẫu đổi mật khẩu của người dùng đã đăng nhập
public class ChangePasswordVm
{
    // === Thông tin xác thực mật khẩu ===

    // Mật khẩu hiện tại của tài khoản để xác minh danh tính người dùng
    [Required(ErrorMessage = "Vui lòng nhập mật khẩu hiện tại.")]
    [DataType(DataType.Password)]
    [Display(Name = "Mật khẩu hiện tại")]
    public string CurrentPassword { get; set; } = string.Empty;

    // Mật khẩu mới muốn thiết lập (yêu cầu độ dài từ 8 đến 100 ký tự)
    [Required(ErrorMessage = "Vui lòng nhập mật khẩu mới.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Mật khẩu cần ít nhất 8 ký tự.")]
    [DataType(DataType.Password)]
    [Display(Name = "Mật khẩu mới")]
    public string NewPassword { get; set; } = string.Empty;

    // Nhập lại mật khẩu mới để kiểm tra trùng khớp với NewPassword
    [Required(ErrorMessage = "Vui lòng xác nhận mật khẩu.")]
    [Compare(nameof(NewPassword), ErrorMessage = "Mật khẩu xác nhận không khớp.")]
    [DataType(DataType.Password)]
    [Display(Name = "Nhập lại mật khẩu mới")]
    public string ConfirmNewPassword { get; set; } = string.Empty;
}
