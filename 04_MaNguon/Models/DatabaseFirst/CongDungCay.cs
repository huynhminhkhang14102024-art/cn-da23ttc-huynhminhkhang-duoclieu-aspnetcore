using System;
using System.Collections.Generic;

namespace DuocLieuMVC.Models.DatabaseFirst;

// === THỰC THỂ CÔNG DỤNG CÂY DƯỢC LIỆU ===
// Ánh xạ bảng CongDungCay trong SQL Server, lưu công dụng điều trị cụ thể của từng cây dược liệu đối với từng loại bệnh.
public partial class CongDungCay
{
    // === KHÓA CHÍNH VÀ KHÓA NGOẠI ===
    // Mã định danh duy nhất của bản ghi công dụng (khóa chính).
    public int MaCongDung { get; set; }

    // Mã cây dược liệu (khóa ngoại tham chiếu CayDuocLieu).
    public int MaCay { get; set; }

    // Mã bệnh liên quan đến công dụng (khóa ngoại tham chiếu Benh).
    public int MaBenh { get; set; }

    // === THUỘC TÍNH DỮ LIỆU ===
    // Nội dung mô tả chi tiết công dụng chữa bệnh của cây dược liệu.
    public string CongDung { get; set; } = null!;

    // Các lưu ý, khuyến cáo hoặc kiêng kỵ khi áp dụng công dụng này.
    public string? LuuY { get; set; }

    // Nguồn tài liệu hoặc trích dẫn y học của công dụng.
    public string? NguonThamKhao { get; set; }

    // Cờ xác nhận công dụng đã được kiểm chứng chuyên môn hay chưa.
    public bool DaXacMinh { get; set; }

    // === THUỘC TÍNH ĐIỀU HƯỚNG ===
    // Tham chiếu đến thực thể bệnh tương ứng với MaBenh.
    public virtual Benh MaBenhNavigation { get; set; } = null!;

    // Tham chiếu đến thực thể cây dược liệu tương ứng với MaCay.
    public virtual CayDuocLieu MaCayNavigation { get; set; } = null!;
}
