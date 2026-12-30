using System;
using System.Collections.Generic;

namespace DuocLieuMVC.Models.DatabaseFirst;

// === THỰC THỂ CÂY DƯỢC LIỆU ===
// Ánh xạ bảng trung tâm CayDuocLieu trong SQL Server, lưu thông tin định danh, đặc điểm hình thái và liên kết nghiệp vụ của cây.
public partial class CayDuocLieu
{
    // === KHÓA CHÍNH VÀ KHÓA NGOẠI ===
    // Mã định danh duy nhất của cây dược liệu (khóa chính).
    public int MaCay { get; set; }

    // Mã nhóm cây mà cây dược liệu này trực thuộc (khóa ngoại tham chiếu NhomCay).
    public int MaNhom { get; set; }

    // === THÔNG TIN ĐỊNH DANH VÀ MÔ TẢ HÌNH THÁI ===
    // Tên thường gọi bằng tiếng Việt của cây dược liệu.
    public string TenCay { get; set; } = null!;

    // Tên khoa học Latinh của cây dược liệu (duy nhất nếu có giá trị).
    public string? TenKhoaHoc { get; set; }

    // Các bộ phận của cây được sử dụng làm thuốc (rễ, thân, lá, hoa, quả...).
    public string? BoPhanDung { get; set; }

    // Mô tả đặc điểm hình thái phần thân cây.
    public string? Than { get; set; }

    // Mô tả đặc điểm hình thái phần lá cây.
    public string? La { get; set; }

    // Mô tả đặc điểm hình thái phần hoa của cây.
    public string? Hoa { get; set; }

    // Mô tả đặc điểm hình thái phần quả hoặc hạt của cây.
    public string? Qua { get; set; }

    // Mô tả đặc điểm hình thái phần rễ hoặc củ của cây.
    public string? Re { get; set; }

    // Mô tả đặc điểm hình thái phần cành nhánh của cây.
    public string? Canh { get; set; }

    // Mô tả tổng quan chung về cây dược liệu, sinh thái và phân bố.
    public string? MoTa { get; set; }

    // Tài liệu chuyên ngành hoặc nguồn tham khảo khoa học của thông tin cây.
    public string? NguonThamKhao { get; set; }

    // === DẤU THỜI GIAN ===
    // Thời điểm tạo bản ghi cây dược liệu (mặc định theo giờ UTC của SQL Server).
    public DateTime NgayTao { get; set; }

    // Thời điểm cập nhật bản ghi gần nhất (null nếu chưa từng chỉnh sửa).
    public DateTime? NgayCapNhat { get; set; }

    // === THUỘC TÍNH ĐIỀU HƯỚNG ===
    // Danh sách hình ảnh minh họa gắn với cây dược liệu này.
    public virtual ICollection<AnhCay> AnhCays { get; set; } = new List<AnhCay>();

    // Danh sách liên kết các vùng trồng đang canh tác cây dược liệu này.
    public virtual ICollection<CayVungTrong> CayVungTrongs { get; set; } = new List<CayVungTrong>();

    // Danh sách các công dụng chữa bệnh của cây dược liệu này.
    public virtual ICollection<CongDungCay> CongDungCays { get; set; } = new List<CongDungCay>();

    // Tham chiếu đến nhóm cây mà cây dược liệu này thuộc về.
    public virtual NhomCay MaNhomNavigation { get; set; } = null!;

    // Danh sách các quy trình canh tác, chăm sóc và thu hái áp dụng cho cây.
    public virtual ICollection<QuyTrinhCanhTac> QuyTrinhCanhTacs { get; set; } = new List<QuyTrinhCanhTac>();

    // Danh sách các thành phần bài thuốc có sử dụng cây dược liệu này.
    public virtual ICollection<ThanhPhanBaiThuoc> ThanhPhanBaiThuocs { get; set; } = new List<ThanhPhanBaiThuoc>();
}
