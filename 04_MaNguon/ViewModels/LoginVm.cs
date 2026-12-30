using System.ComponentModel.DataAnnotations;

namespace DuocLieuMVC.ViewModels;

// ViewModel dùng cho biểu mẫu đăng nhập tài khoản người dùng
public class LoginVm
{
    // === Thông tin đăng nhập ===

    // Địa chỉ email đăng nhập của người dùng (bắt buộc và phải đúng định dạng email)
    [Required(ErrorMessage = "Vui lòng nhập email.")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    // Mật khẩu đăng nhập của người dùng
    [Required(ErrorMessage = "Vui lòng nhập mật khẩu.")]
    [DataType(DataType.Password)]
    [Display(Name = "Mật khẩu")]
    public string Password { get; set; } = string.Empty;

    // === Tùy chọn phiên đăng nhập ===

    // Tùy chọn duy trì cookie đăng nhập bền vững giữa các phiên trình duyệt
    [Display(Name = "Ghi nhớ đăng nhập")]
    public bool RememberMe { get; set; }

    // Đường dẫn chuyển hướng trở lại sau khi đăng nhập (nếu có)
    public string? ReturnUrl { get; set; }
}
