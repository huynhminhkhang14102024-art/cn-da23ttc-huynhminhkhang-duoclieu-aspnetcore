using System;
using System.Collections.Generic;

namespace DuocLieuMVC.Models.DatabaseFirst;

// === THỰC THỂ QUY TRÌNH CANH TÁC ===
// Ánh xạ bảng QuyTrinhCanhTac trong SQL Server, lưu hướng dẫn kỹ thuật trồng, chăm sóc và thu hái cho từng cây dược liệu.
public partial class QuyTrinhCanhTac
{
    // === KHÓA CHÍNH VÀ KHÓA NGOẠI ===
    // Mã định danh duy nhất của quy trình canh tác (khóa chính).
    public int MaQuyTrinh { get; set; }

    // Mã cây dược liệu áp dụng quy trình này (khóa ngoại tham chiếu CayDuocLieu).
    public int MaCay { get; set; }

    // === THUỘC TÍNH DỮ LIỆU ===
    // Tên gọi của quy trình canh tác (duy nhất theo từng cây).
    public string TenQuyTrinh { get; set; } = null!;

    // Mục đích sử dụng hoặc tiêu chuẩn áp dụng của quy trình (ví dụ: GACP-WHO, lấy lá, lấy củ...).
    public string? MucDichSuDung { get; set; }

    // Hướng dẫn chi tiết kỹ thuật làm đất, chọn giống và trồng cây.
    public string? QuyTrinhTrong { get; set; }

    // Hướng dẫn chăm sóc, tưới nước, bón phân và phòng trừ sâu bệnh.
    public string? ChamSoc { get; set; }

    // Hướng dẫn thời điểm, phương pháp thu hái và sơ chế sau thu hoạch.
    public string? ThuHai { get; set; }

    // Ghi chú kỹ thuật bổ sung trong quá trình canh tác.
    public string? GhiChu { get; set; }

    // Nguồn tài liệu kỹ thuật hoặc hướng dẫn tham khảo.
    public string? NguonThamKhao { get; set; }

    // === THUỘC TÍNH ĐIỀU HƯỚNG ===
    // Tham chiếu đến thực thể cây dược liệu tương ứng với MaCay.
    public virtual CayDuocLieu MaCayNavigation { get; set; } = null!;
}
