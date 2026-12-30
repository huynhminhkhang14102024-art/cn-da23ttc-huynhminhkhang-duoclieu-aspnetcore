using System;
using System.Collections.Generic;

namespace DuocLieuMVC.Models.DatabaseFirst;

// === THỰC THỂ LIÊN KẾT BÀI THUỐC - TÁC DỤNG PHỤ ===
// Ánh xạ bảng trung gian BaiThuocTacDungPhu, biểu diễn quan hệ nhiều-nhiều giữa bài thuốc và các tác dụng phụ cần cảnh báo.
public partial class BaiThuocTacDungPhu
{
    // === KHÓA CHÍNH PHỨC HỢP VÀ KHÓA NGOẠI ===
    // Mã bài thuốc (một phần của khóa chính phức hợp, tham chiếu BaiThuoc).
    public int MaBaiThuoc { get; set; }

    // Mã tác dụng phụ (một phần của khóa chính phức hợp, tham chiếu TacDungPhu).
    public int MaTDP { get; set; }

    // === THUỘC TÍNH DỮ LIỆU ===
    // Lưu ý cụ thể khi gặp tác dụng phụ này trong quá trình sử dụng bài thuốc.
    public string? LuuY { get; set; }

    // === THUỘC TÍNH ĐIỀU HƯỚNG ===
    // Tham chiếu đến thực thể bài thuốc tương ứng với MaBaiThuoc.
    public virtual BaiThuoc MaBaiThuocNavigation { get; set; } = null!;

    // Tham chiếu đến thực thể tác dụng phụ tương ứng với MaTDP.
    public virtual TacDungPhu MaTDPNavigation { get; set; } = null!;
}
