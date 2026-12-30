using System;
using System.Collections.Generic;

namespace DuocLieuMVC.Models.DatabaseFirst;

// === THỰC THỂ BỆNH ===
// Ánh xạ bảng Benh trong SQL Server, lưu danh mục các bệnh lý cùng triệu chứng và mô tả tổng quan.
public partial class Benh
{
    // === KHÓA CHÍNH ===
    // Mã định danh duy nhất của bệnh (khóa chính).
    public int MaBenh { get; set; }

    // === THUỘC TÍNH DỮ LIỆU ===
    // Tên gọi của bệnh (duy nhất trong hệ thống).
    public string TenBenh { get; set; } = null!;

    // Danh sách hoặc mô tả các triệu chứng thường gặp của bệnh.
    public string? TrieuChung { get; set; }

    // Mô tả chi tiết về nguyên nhân, biểu hiện và đặc điểm của bệnh.
    public string? MoTaBenh { get; set; }

    // === THUỘC TÍNH ĐIỀU HƯỚNG ===
    // Danh sách liên kết các bài thuốc có tác dụng hỗ trợ điều trị bệnh này.
    public virtual ICollection<BaiThuocBenh> BaiThuocBenhs { get; set; } = new List<BaiThuocBenh>();

    // Danh sách các công dụng của cây dược liệu liên quan đến bệnh này.
    public virtual ICollection<CongDungCay> CongDungCays { get; set; } = new List<CongDungCay>();
}
