using System;
using System.Collections.Generic;

namespace DuocLieuMVC.Models.DatabaseFirst;

// === THỰC THỂ VAI TRÒ (LƯỢC ĐỒ SQL SERVER) ===
// Ánh xạ bảng VaiTro trong cơ sở dữ liệu Database First, định nghĩa các nhóm quyền hạn gán cho tài khoản.
public partial class VaiTro
{
    // === KHÓA CHÍNH ===
    // Mã định danh của vai trò (khóa chính, giá trị được gán trực tiếp không tự tăng).
    public int MaVaiTro { get; set; }

    // === THUỘC TÍNH DỮ LIỆU ===
    // Tên vai trò trong hệ thống (duy nhất).
    public string TenVaiTro { get; set; } = null!;

    // Mô tả chi tiết phạm vi quyền hạn của vai trò.
    public string? MoTa { get; set; }

    // === THUỘC TÍNH ĐIỀU HƯỚNG ===
    // Danh sách các tài khoản được gán vai trò này.
    public virtual ICollection<TaiKhoan> TaiKhoans { get; set; } = new List<TaiKhoan>();
}
