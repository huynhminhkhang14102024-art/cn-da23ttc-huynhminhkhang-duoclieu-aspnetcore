using System.ComponentModel.DataAnnotations;

namespace DuocLieuMVC.ViewModels;

// ViewModel dùng cho biểu mẫu đăng ký tài khoản người dùng mới
public class RegisterVm
{
    // === Thông tin cá nhân ===

    // Họ và tên đầy đủ của người dùng (bắt buộc nhập, tối đa 100 ký tự)
    [Required(ErrorMessage = "Vui lòng nhập họ tên.")]
    [StringLength(100)]
    [Display(Name = "Họ và tên")]
    public string FullName { get; set; } = string.Empty;

    // Địa chỉ email dùng làm tên đăng nhập và liên hệ (bắt buộc, đúng định dạng email)
    [Required]
    [EmailAddress]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    // === Thông tin mật khẩu ===

    // Mật khẩu khởi tạo cho tài khoản mới
    [Required]
    [DataType(DataType.Password)]
    [Display(Name = "Mật khẩu")]
    public string Password { get; set; } = string.Empty;

    // Mật khẩu nhập lại để đối chiếu trùng khớp với Password
    [Required]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Mật khẩu nhập lại chưa khớp.")]
    [Display(Name = "Nhập lại mật khẩu")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
