using System;
using System.Collections.Generic;

namespace DuocLieuMVC.Models.DatabaseFirst;

// === THỰC THỂ TÀI KHOẢN (LƯỢC ĐỒ SQL SERVER) ===
// Ánh xạ bảng TaiKhoan trong cơ sở dữ liệu Database First, lưu thông tin đăng nhập, mật khẩu băm và vai trò người dùng.
public partial class TaiKhoan
{
    // === KHÓA CHÍNH VÀ KHÓA NGOẠI ===
    // Mã định danh duy nhất của tài khoản (khóa chính).
    public int MaTK { get; set; }

    // Mã vai trò được gán cho tài khoản (khóa ngoại tham chiếu VaiTro).
    public int MaVaiTro { get; set; }

    // === THUỘC TÍNH DỮ LIỆU ===
    // Tên đăng nhập của tài khoản (duy nhất trong hệ thống).
    public string TenDN { get; set; } = null!;

    // Chuỗi mật khẩu đã được băm bảo mật.
    public string MatKhauHash { get; set; } = null!;

    // Họ và tên hiển thị của chủ tài khoản.
    public string? HoTen { get; set; }

    // Địa chỉ email liên hệ của tài khoản (duy nhất nếu không null).
    public string? Email { get; set; }

    // Trạng thái hoạt động của tài khoản (true: đang kích hoạt, false: bị khóa/vô hiệu hóa).
    public bool TrangThai { get; set; }

    // Thời điểm tạo tài khoản theo giờ UTC của máy chủ SQL Server.
    public DateTime NgayTao { get; set; }

    // === THUỘC TÍNH ĐIỀU HƯỚNG ===
    // Tham chiếu đến thực thể vai trò tương ứng với MaVaiTro.
    public virtual VaiTro MaVaiTroNavigation { get; set; } = null!;
}
