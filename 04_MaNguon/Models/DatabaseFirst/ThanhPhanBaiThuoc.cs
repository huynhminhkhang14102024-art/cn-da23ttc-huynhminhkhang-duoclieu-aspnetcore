using System;
using System.Collections.Generic;

namespace DuocLieuMVC.Models.DatabaseFirst;

// === THỰC THỂ THÀNH PHẦN BÀI THUỐC ===
// Ánh xạ bảng ThanhPhanBaiThuoc trong SQL Server, lưu chi tiết từng vị thuốc (cây, bộ phận dùng, liều lượng, đơn vị) trong bài thuốc.
public partial class ThanhPhanBaiThuoc
{
    // === KHÓA CHÍNH VÀ KHÓA NGOẠI ===
    // Mã định danh duy nhất của dòng thành phần bài thuốc (khóa chính).
    public int MaThanhPhan { get; set; }

    // Mã bài thuốc chứa thành phần này (khóa ngoại tham chiếu BaiThuoc).
    public int MaBaiThuoc { get; set; }

    // Mã cây dược liệu được dùng làm thành phần (khóa ngoại tham chiếu CayDuocLieu).
    public int MaCay { get; set; }

    // === THUỘC TÍNH DỮ LIỆU ===
    // Bộ phận cụ thể của cây được sử dụng trong bài thuốc (ví dụ: rễ, lá khô, thân...).
    public string BoPhanDung { get; set; } = null!;

    // Định lượng sử dụng của vị thuốc này trong công thức bài thuốc.
    public decimal? LieuLuong { get; set; }

    // Đơn vị đo lường đi kèm với liều lượng (ví dụ: g, mg, ml, nắm...).
    public string? DonVi { get; set; }

    // Ghi chú bổ sung về cách sơ chế riêng cho thành phần này (sao vàng, tẩm mật...).
    public string? GhiChu { get; set; }

    // === THUỘC TÍNH ĐIỀU HƯỚNG ===
    // Tham chiếu đến thực thể bài thuốc tương ứng với MaBaiThuoc.
    public virtual BaiThuoc MaBaiThuocNavigation { get; set; } = null!;

    // Tham chiếu đến thực thể cây dược liệu tương ứng với MaCay.
    public virtual CayDuocLieu MaCayNavigation { get; set; } = null!;
}
