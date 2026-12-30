using System;
using System.Collections.Generic;

namespace DuocLieuMVC.Models.DatabaseFirst;

// === THỰC THỂ VÙNG TRỒNG DƯỢC LIỆU ===
// Ánh xạ bảng VungTrong trong SQL Server, lưu thông tin địa điểm, quy mô, diện tích và các chỉ số kinh tế của vùng trồng.
public partial class VungTrong
{
    // === KHÓA CHÍNH ===
    // Mã định danh duy nhất của vùng trồng (khóa chính).
    public int MaVung { get; set; }

    // === THUỘC TÍNH DỮ LIỆU ===
    // Tên gọi của vùng trồng dược liệu (duy nhất trong hệ thống).
    public string TenVung { get; set; } = null!;

    // Địa chỉ hành chính hoặc vị trí địa lý của vùng trồng.
    public string DiaChi { get; set; } = null!;

    // Phân loại quy mô sản xuất của vùng trồng (hộ gia đình, hợp tác xã, vùng chuyên canh...).
    public string? QuyMo { get; set; }

    // Tổng diện tích canh tác của vùng trồng.
    public decimal? DienTich { get; set; }

    // Tổng chi phí đầu tư, vận hành của vùng trồng.
    public decimal? ChiPhi { get; set; }

    // Tổng doanh thu ước tính hoặc ghi nhận của vùng trồng.
    public decimal? DoanhThu { get; set; }

    // Ghi chú bổ sung về điều kiện khí hậu, thổ nhưỡng hoặc tình hình sản xuất.
    public string? GhiChu { get; set; }

    // Thời điểm cập nhật số liệu gần nhất theo giờ UTC của SQL Server.
    public DateTime NgayCapNhatSoLieu { get; set; }

    // === THUỘC TÍNH ĐIỀU HƯỚNG ===
    // Danh sách liên kết các cây dược liệu đang được trồng tại vùng này.
    public virtual ICollection<CayVungTrong> CayVungTrongs { get; set; } = new List<CayVungTrong>();
}
