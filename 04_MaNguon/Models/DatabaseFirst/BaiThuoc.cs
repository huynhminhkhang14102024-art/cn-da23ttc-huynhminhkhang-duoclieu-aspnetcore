using System;
using System.Collections.Generic;

namespace DuocLieuMVC.Models.DatabaseFirst;

// === THỰC THỂ BÀI THUỐC ===
// Ánh xạ bảng BaiThuoc trong SQL Server, lưu thông tin tên bài thuốc, cách bào chế, cách dùng, liều lượng và trạng thái xác minh.
public partial class BaiThuoc
{
    // === KHÓA CHÍNH ===
    // Mã định danh duy nhất của bài thuốc (khóa chính).
    public int MaBaiThuoc { get; set; }

    // === THUỘC TÍNH DỮ LIỆU ===
    // Tên gọi chính thức của bài thuốc (duy nhất trong hệ thống).
    public string TenBaiThuoc { get; set; } = null!;

    // Hướng dẫn chi tiết cách sơ chế, sắc thuốc hoặc bào chế bài thuốc.
    public string? CachBaoChe { get; set; }

    // Hướng dẫn cách sử dụng bài thuốc (uống, đắp ngoài, thời điểm dùng...).
    public string? CachDung { get; set; }

    // Liều lượng sử dụng khuyến nghị cho mỗi lần hoặc mỗi ngày.
    public string? LieuLuongDung { get; set; }

    // Các lưu ý quan trọng, chống chỉ định hoặc thận trọng khi dùng bài thuốc.
    public string? LuuY { get; set; }

    // Tài liệu, sách y học hoặc nguồn tham khảo của bài thuốc.
    public string? NguonThamKhao { get; set; }

    // Cờ đánh dấu bài thuốc đã được chuyên gia hoặc quản trị viên xác minh hay chưa.
    public bool DaXacMinh { get; set; }

    // === THUỘC TÍNH ĐIỀU HƯỚNG ===
    // Danh sách liên kết các bệnh mà bài thuốc này hỗ trợ điều trị.
    public virtual ICollection<BaiThuocBenh> BaiThuocBenhs { get; set; } = new List<BaiThuocBenh>();

    // Danh sách liên kết các tác dụng phụ có thể phát sinh khi dùng bài thuốc.
    public virtual ICollection<BaiThuocTacDungPhu> BaiThuocTacDungPhus { get; set; } = new List<BaiThuocTacDungPhu>();

    // Danh sách các thành phần cây dược liệu cấu thành nên bài thuốc.
    public virtual ICollection<ThanhPhanBaiThuoc> ThanhPhanBaiThuocs { get; set; } = new List<ThanhPhanBaiThuoc>();
}
