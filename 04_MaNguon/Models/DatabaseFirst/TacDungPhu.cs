using System;
using System.Collections.Generic;

namespace DuocLieuMVC.Models.DatabaseFirst;

// === THỰC THỂ TÁC DỤNG PHỤ ===
// Ánh xạ bảng TacDungPhu trong SQL Server, lưu danh mục các phản ứng không mong muốn, mức độ và hướng dẫn xử lý.
public partial class TacDungPhu
{
    // === KHÓA CHÍNH ===
    // Mã định danh duy nhất của tác dụng phụ (khóa chính).
    public int MaTDP { get; set; }

    // === THUỘC TÍNH DỮ LIỆU ===
    // Tên gọi của tác dụng phụ (duy nhất trong hệ thống).
    public string TenTDP { get; set; } = null!;

    // Mô tả chi tiết biểu hiện lâm sàng của tác dụng phụ.
    public string? MoTa { get; set; }

    // Mức độ nghiêm trọng của tác dụng phụ (nhẹ, trung bình, nặng...).
    public string? MucDo { get; set; }

    // Hướng dẫn cách xử lý ban đầu hoặc khuyến nghị y tế khi gặp tác dụng phụ.
    public string? CachXuLy { get; set; }

    // Các lưu ý phòng ngừa hoặc đối tượng dễ gặp rủi ro.
    public string? LuuY { get; set; }

    // === THUỘC TÍNH ĐIỀU HƯỚNG ===
    // Danh sách liên kết các bài thuốc có khả năng gây ra tác dụng phụ này.
    public virtual ICollection<BaiThuocTacDungPhu> BaiThuocTacDungPhus { get; set; } = new List<BaiThuocTacDungPhu>();
}
