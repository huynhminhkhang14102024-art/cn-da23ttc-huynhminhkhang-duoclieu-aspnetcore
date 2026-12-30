using System;
using System.Collections.Generic;

namespace DuocLieuMVC.Models.DatabaseFirst;

// === THỰC THỂ NHÓM CÂY DƯỢC LIỆU ===
// Ánh xạ bảng NhomCay trong SQL Server, dùng để phân loại các cây dược liệu theo nhóm công dụng hoặc họ thực vật.
public partial class NhomCay
{
    // === KHÓA CHÍNH ===
    // Mã định danh duy nhất của nhóm cây (khóa chính).
    public int MaNhom { get; set; }

    // === THUỘC TÍNH DỮ LIỆU ===
    // Tên nhóm cây dược liệu (duy nhất trong hệ thống).
    public string TenNhom { get; set; } = null!;

    // Mô tả khái quát đặc trưng của nhóm cây dược liệu.
    public string? MoTaNhom { get; set; }

    // === THUỘC TÍNH ĐIỀU HƯỚNG ===
    // Danh sách các cây dược liệu thuộc nhóm này.
    public virtual ICollection<CayDuocLieu> CayDuocLieus { get; set; } = new List<CayDuocLieu>();
}
