using System;
using System.Collections.Generic;

namespace DuocLieuMVC.Models.DatabaseFirst;

// === THỰC THỂ HÌNH ẢNH CÂY DƯỢC LIỆU ===
// Ánh xạ bảng AnhCay trong SQL Server, lưu trữ danh sách ảnh minh họa và cờ ảnh đại diện cho từng cây dược liệu.
public partial class AnhCay
{
    // === KHÓA CHÍNH VÀ KHÓA NGOẠI ===
    // Mã định danh duy nhất của hình ảnh (khóa chính).
    public int MaAnh { get; set; }

    // Mã cây dược liệu sở hữu hình ảnh này (khóa ngoại tham chiếu CayDuocLieu).
    public int MaCay { get; set; }

    // === THUỘC TÍNH DỮ LIỆU ===
    // Đường dẫn tệp ảnh hoặc URL hiển thị hình ảnh của cây dược liệu.
    public string DuongDan { get; set; } = null!;

    // Mô tả ngắn gọn nội dung hoặc chú thích của hình ảnh (có thể để trống).
    public string? MoTaAnh { get; set; }

    // Cờ đánh dấu ảnh này có phải là ảnh đại diện chính của cây dược liệu hay không.
    public bool LaAnhDaiDien { get; set; }

    // === THUỘC TÍNH ĐIỀU HƯỚNG ===
    // Tham chiếu đến thực thể cây dược liệu tương ứng với MaCay.
    public virtual CayDuocLieu MaCayNavigation { get; set; } = null!;
}
