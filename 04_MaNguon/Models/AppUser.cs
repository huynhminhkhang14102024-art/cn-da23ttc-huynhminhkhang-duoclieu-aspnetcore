using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace DuocLieuMVC.Models;

// === MÔ HÌNH NGƯỜI DÙNG ỨNG DỤNG (IDENTITY) ===
// Lớp AppUser mở rộng IdentityUser của ASP.NET Core Identity để bổ sung họ tên và thời điểm tạo tài khoản.
public class AppUser : IdentityUser
{
    // === THUỘC TÍNH MỞ RỘNG ===
    // Họ và tên đầy đủ của người dùng, giới hạn tối đa 100 ký tự.
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    // Thời điểm khởi tạo tài khoản theo múi giờ chuẩn quốc tế (UTC).
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
