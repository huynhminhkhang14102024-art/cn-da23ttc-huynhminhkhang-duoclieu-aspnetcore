using System.ComponentModel.DataAnnotations;

namespace DuocLieuMVC.ViewModels;

// ViewModel dùng cho biểu mẫu thêm mới và chỉnh sửa thông tin cây dược liệu
public class CayDuocLieuFormVm
{
    // === Định danh & thông tin cơ bản ===

    // Mã định danh duy nhất của cây dược liệu (0 khi tạo mới)
    public int MaCay { get; set; }

    // Tên thường gọi của cây dược liệu (bắt buộc nhập, tối đa 150 ký tự)
    [Required(ErrorMessage = "Vui lòng nhập tên cây.")]
    [StringLength(150, ErrorMessage = "Tên cây không được vượt quá 150 ký tự.")]
    [Display(Name = "Tên cây dược liệu")]
    public string TenCay { get; set; } = string.Empty;

    // Tên khoa học theo danh pháp thực vật (tùy chọn, tối đa 255 ký tự)
    [StringLength(255, ErrorMessage = "Tên khoa học không được vượt quá 255 ký tự.")]
    [Display(Name = "Tên khoa học")]
    public string? TenKhoaHoc { get; set; }

    // Mã nhóm cây dược liệu mà cây trực thuộc (bắt buộc chọn giá trị hợp lệ >= 1)
    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn nhóm cây.")]
    [Display(Name = "Nhóm cây")]
    public int MaNhom { get; set; }

    // Các bộ phận của cây được sử dụng làm dược liệu (tối đa 255 ký tự)
    [StringLength(255)]
    [Display(Name = "Bộ phận dùng")]
    public string? BoPhanDung { get; set; }

    // === Đặc điểm hình thái thực vật ===

    // Đặc điểm hình thái của thân cây
    [Display(Name = "Thân")]
    public string? Than { get; set; }

    // Đặc điểm hình thái của lá cây
    [Display(Name = "Lá")]
    public string? La { get; set; }

    // Đặc điểm hình thái của hoa
    [Display(Name = "Hoa")]
    public string? Hoa { get; set; }

    // Đặc điểm hình thái của quả
    [Display(Name = "Quả")]
    public string? Qua { get; set; }

    // Đặc điểm hình thái của rễ cây
    [Display(Name = "Rễ")]
    public string? Re { get; set; }

    // Đặc điểm hình thái của cành cây
    [Display(Name = "Cành")]
    public string? Canh { get; set; }

    // === Mô tả tổng quan & tài liệu tham khảo ===

    // Mô tả chi tiết về cây dược liệu
    [Display(Name = "Mô tả")]
    public string? MoTa { get; set; }

    // Nguồn sách, tài liệu khoa học tham khảo (tối đa 500 ký tự)
    [StringLength(500)]
    [Display(Name = "Nguồn tham khảo")]
    public string? NguonThamKhao { get; set; }

    // === Hình ảnh đại diện ===

    // Tệp hình ảnh mới được người dùng tải lên từ biểu mẫu
    [Display(Name = "Ảnh cây dược liệu (JPG, PNG hoặc WebP; tối đa 5 MB)")]
    public IFormFile? ImageFile { get; set; }

    // Đường dẫn ảnh đại diện hiện tại của cây (dùng để hiển thị khi chỉnh sửa)
    public string? CurrentImageUrl { get; set; }
}
