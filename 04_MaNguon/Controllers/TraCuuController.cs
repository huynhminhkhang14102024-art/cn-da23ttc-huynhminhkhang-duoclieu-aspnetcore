// === TẦNG TRÌNH BÀY (UI / CONTROLLER) CHO CHỨC NĂNG TRA CỨU ===
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DuocLieuMVC.BLL;

namespace DuocLieuMVC.Controllers;

// Controller công khai phục vụ tra cứu: Bệnh, Công dụng, Bài thuốc (danh sách & chi tiết), Vùng trồng và Quy trình canh tác.
// Tuân thủ chặt mô hình 3 lớp: Controller chỉ gọi Tầng nghiệp vụ (BLL), không truy cập trực tiếp DbContext.
[AllowAnonymous]
public class TraCuuController : Controller
{
    // === Khai báo các dịch vụ Tầng nghiệp vụ (BLL) ===
    private readonly IBenhBll _benhBll;
    private readonly ICongDungBll _congDungBll;
    private readonly IBaiThuocBll _baiThuocBll;
    private readonly IVungTrongBll _vungTrongBll;
    private readonly IQuyTrinhBll _quyTrinhBll;

    // Khởi tạo controller với các dịch vụ BLL được tiêm qua Dependency Injection
    public TraCuuController(
        IBenhBll benhBll,
        ICongDungBll congDungBll,
        IBaiThuocBll baiThuocBll,
        IVungTrongBll vungTrongBll,
        IQuyTrinhBll quyTrinhBll)
    {
        _benhBll = benhBll;
        _congDungBll = congDungBll;
        _baiThuocBll = baiThuocBll;
        _vungTrongBll = vungTrongBll;
        _quyTrinhBll = quyTrinhBll;
    }

    // === B. Tra cứu theo Bệnh ===
    // Gọi BenhBll lấy danh sách bệnh đã tách biệt kèm triệu chứng, mô tả, cây dược liệu hỗ trợ và bài thuốc điều trị
    [HttpGet]
    public async Task<IActionResult> Benh(string? q, int? maBenh) =>
        View("Benh", await _benhBll.GetLookupPageAsync(q, maBenh));

    // === Tra cứu Công dụng dược liệu ===
    // Gọi CongDungBll lấy danh sách công dụng gắn với từng cây dược liệu và bệnh lý
    [HttpGet]
    public async Task<IActionResult> CongDung(string? q, int? maBenh) =>
        View("CongDung", await _congDungBll.GetLookupPageAsync(q, maBenh));

    // === A. Tra cứu danh sách Bài thuốc ===
    // Gọi BaiThuocBll lấy danh sách bài thuốc kèm đầy đủ thành phần (cây, bộ phận dùng, liều lượng, đơn vị), bệnh và tác dụng phụ
    [HttpGet]
    public async Task<IActionResult> BaiThuoc(string? q) =>
        View("BaiThuoc", await _baiThuocBll.GetLookupPageAsync(q));

    // === A. Xem chi tiết một Bài thuốc ===
    // Hiển thị trọn vẹn bảng thành phần bài thuốc (Cây, Bộ phận dùng, Liều lượng, Đơn vị tính), cách bào chế, cách dùng và tác dụng phụ
    [HttpGet]
    public async Task<IActionResult> ChiTietBaiThuoc(int id)
    {
        var remedy = await _baiThuocBll.GetDetailAsync(id);
        if (remedy is null)
        {
            return NotFound();
        }

        return View("ChiTietBaiThuoc", remedy);
    }

    // === C. Tra cứu Vùng trồng dược liệu ===
    // Gọi VungTrongBll lấy đúng các thông tin vùng trồng (tên vùng, địa chỉ, quy mô, diện tích, ghi chú và cây trồng)
    [HttpGet]
    public async Task<IActionResult> VungTrong(string? q) =>
        View("VungTrong", await _vungTrongBll.GetLookupPageAsync(q));

    // === D. Tra cứu Quy trình trồng & thu hái dược liệu ===
    // Gọi QuyTrinhBll lấy đầy đủ quy trình canh tác theo từ khóa hoặc theo từng loài cây cụ thể (ví dụ: Atiso)
    [HttpGet]
    public async Task<IActionResult> QuyTrinh(string? q, int? maCay) =>
        View("QuyTrinh", await _quyTrinhBll.GetLookupPageAsync(q, maCay));
}
