using System;
using System.Collections.Generic;

namespace DuocLieuMVC.Models.DatabaseFirst;

// === THỰC THỂ LIÊN KẾT BÀI THUỐC - BỆNH ===
// Ánh xạ bảng trung gian BaiThuocBenh, biểu diễn quan hệ nhiều-nhiều giữa bài thuốc và các bệnh được điều trị.
public partial class BaiThuocBenh
{
    // === KHÓA CHÍNH PHỨC HỢP VÀ KHÓA NGOẠI ===
    // Mã bài thuốc (một phần của khóa chính phức hợp, tham chiếu BaiThuoc).
    public int MaBaiThuoc { get; set; }

    // Mã bệnh (một phần của khóa chính phức hợp, tham chiếu Benh).
    public int MaBenh { get; set; }

    // === THUỘC TÍNH DỮ LIỆU ===
    // Ghi chú bổ sung về hiệu quả hoặc phạm vi áp dụng của bài thuốc đối với bệnh này.
    public string? GhiChu { get; set; }

    // === THUỘC TÍNH ĐIỀU HƯỚNG ===
    // Tham chiếu đến thực thể bài thuốc tương ứng với MaBaiThuoc.
    public virtual BaiThuoc MaBaiThuocNavigation { get; set; } = null!;

    // Tham chiếu đến thực thể bệnh tương ứng với MaBenh.
    public virtual Benh MaBenhNavigation { get; set; } = null!;
}
