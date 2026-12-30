using System;
using System.Collections.Generic;

namespace DuocLieuMVC.Models.DatabaseFirst;

// === THỰC THỂ LIÊN KẾT CÂY DƯỢC LIỆU - VÙNG TRỒNG ===
// Ánh xạ bảng trung gian CayVungTrong, lưu thông tin diện tích, thời điểm bắt đầu và ghi chú trồng từng cây tại từng vùng.
public partial class CayVungTrong
{
    // === KHÓA CHÍNH PHỨC HỢP VÀ KHÓA NGOẠI ===
    // Mã cây dược liệu (một phần của khóa chính phức hợp, tham chiếu CayDuocLieu).
    public int MaCay { get; set; }

    // Mã vùng trồng (một phần của khóa chính phức hợp, tham chiếu VungTrong).
    public int MaVung { get; set; }

    // === THUỘC TÍNH DỮ LIỆU ===
    // Diện tích thực tế trồng loại cây dược liệu này tại vùng trồng tương ứng.
    public decimal? DienTichTrong { get; set; }

    // Ngày bắt đầu triển khai trồng cây tại vùng này.
    public DateOnly? NgayBatDau { get; set; }

    // Ghi chú bổ sung về tình hình sinh trưởng hoặc kế hoạch canh tác.
    public string? GhiChu { get; set; }

    // === THUỘC TÍNH ĐIỀU HƯỚNG ===
    // Tham chiếu đến thực thể cây dược liệu tương ứng với MaCay.
    public virtual CayDuocLieu MaCayNavigation { get; set; } = null!;

    // Tham chiếu đến thực thể vùng trồng tương ứng với MaVung.
    public virtual VungTrong MaVungNavigation { get; set; } = null!;
}
