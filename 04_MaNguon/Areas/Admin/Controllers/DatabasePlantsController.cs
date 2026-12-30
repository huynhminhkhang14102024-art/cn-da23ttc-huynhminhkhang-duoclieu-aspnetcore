using DuocLieuMVC.BLL;
using DuocLieuMVC.Models.DatabaseFirst;
using DuocLieuMVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DuocLieuMVC.Areas.Admin.Controllers;

// Controller quản trị cây dược liệu (danh sách, thêm mới, chỉnh sửa, tải ảnh và xóa) trong khu vực Admin.
[Area("Admin")]
[Authorize(Roles = "Admin")]
public class DatabasePlantsController : Controller
{
    // === Hằng số & phụ thuộc ===

    // Giới hạn dung lượng tối đa cho mỗi tệp ảnh tải lên (5 MB).
    private const long MaxImageSizeBytes = 5 * 1024 * 1024;

    // Các dịch vụ truy cập cơ sở dữ liệu, môi trường webroot và ghi nhật ký.
    private readonly AdminPlantBll _plants;
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<DatabasePlantsController> _logger;

    // Tiêm DbContext, IWebHostEnvironment và ILogger qua hàm khởi tạo.
    public DatabasePlantsController(
        AdminPlantBll db,
        IWebHostEnvironment environment,
        ILogger<DatabasePlantsController> logger)
    {
        _plants = db;
        _environment = environment;
        _logger = logger;
    }

    // === Danh sách & lọc cây dược liệu ===

    // Hiển thị danh sách cây dược liệu có hỗ trợ tìm theo tên/tên khoa học và lọc theo nhóm cây.
    public async Task<IActionResult> Index(string? q, int? maNhom)
    {

        // Giữ lại giá trị lọc hiện tại và nạp danh sách nhóm cây cho dropdown.
        ViewBag.Query = q;
        ViewBag.MaNhom = maNhom;
        ViewBag.Groups = new SelectList(
            await _plants.GroupsAsync(),
            "MaNhom",
            "TenNhom",
            maNhom);

        // Sắp xếp theo tên cây tăng dần và trả kết quả sang View.
        return View(await _plants.SearchAsync(q, maNhom));
    }

    // === Thêm mới cây dược liệu ===

    // Hiển thị biểu mẫu thêm mới cây dược liệu.
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await SetGroupsAsync();
        return View("Form", new CayDuocLieuFormVm());
    }

    // Tiếp nhận dữ liệu biểu mẫu và ảnh tải lên để tạo mới cây dược liệu trong một giao dịch (transaction).
    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<IActionResult> Create(CayDuocLieuFormVm model)
    {
        // Kiểm tra nhóm cây tồn tại, trùng tên khoa học và đọc kiểm tra ảnh tải lên.
        await ValidateReferencesAsync(model);
        var uploadedImage = await ReadUploadedImageAsync(model.ImageFile);
        if (!ModelState.IsValid)
        {
            await SetGroupsAsync(model.MaNhom);
            return View("Form", model);
        }

        // Khởi tạo thực thể mới và sao chép dữ liệu từ biểu mẫu.
        var cay = new CayDuocLieu();
        string? savedImagePath = null;

        try
        {
            savedImagePath = uploadedImage is null ? null : await PersistImageAsync(uploadedImage);
            var imageUrl = savedImagePath is null ? null : "/uploads/plants/" + Path.GetFileName(savedImagePath);
            await _plants.SaveAsync(model, cay, imageUrl, create: true);
            TempData["Success"] = "Đã thêm cây dược liệu vào SQL Server.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException exception)
        {
            // Dọn tệp ảnh vừa ghi (nếu có) khi lưu cơ sở dữ liệu thất bại.
            DeleteUploadedFile(savedImagePath);
            _logger.LogError(exception, "Không thể thêm cây dược liệu vào database-first database.");
            ModelState.AddModelError(string.Empty, "Không thể lưu cây. Vui lòng kiểm tra dữ liệu và kết nối cơ sở dữ liệu.");
        }
        catch (IOException exception)
        {
            DeleteUploadedFile(savedImagePath);
            _logger.LogError(exception, "Không thể lưu ảnh cho cây dược liệu mới.");
            ModelState.AddModelError(string.Empty, "Không thể lưu ảnh lên máy chủ. Vui lòng thử lại.");
        }
        catch (UnauthorizedAccessException exception)
        {
            DeleteUploadedFile(savedImagePath);
            _logger.LogError(exception, "Ứng dụng không có quyền ghi ảnh cây dược liệu mới.");
            ModelState.AddModelError(string.Empty, "Máy chủ chưa được cấp quyền lưu ảnh. Vui lòng liên hệ quản trị viên.");
        }

        await SetGroupsAsync(model.MaNhom);
        return View("Form", model);
    }

    // === Chỉnh sửa cây dược liệu ===

    // Hiển thị biểu mẫu chỉnh sửa thông tin và ảnh đại diện của cây dược liệu.
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var cay = await _plants.FindAsync(id);
        if (cay is null)
        {
            return NotFound();
        }

        await SetGroupsAsync(cay.MaNhom);
        return View("Form", ToFormModel(cay));
    }

    // Cập nhật thông tin cây dược liệu và thay ảnh đại diện mới nếu người dùng tải tệp ảnh lên.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<IActionResult> Edit(int id, CayDuocLieuFormVm model)
    {
        // Đảm bảo mã cây trên URL khớp với mã cây trong biểu mẫu.
        if (id != model.MaCay)
        {
            return BadRequest();
        }

        // Nạp bản ghi cây kèm danh sách ảnh hiện có.
        var cay = await _plants.FindAsync(id);
        if (cay is null)
        {
            return NotFound();
        }

        // Giữ lại đường dẫn ảnh đại diện hiện tại để hiển thị lại nếu có lỗi kiểm tra dữ liệu.
        model.CurrentImageUrl = cay.AnhCays
            .OrderByDescending(image => image.LaAnhDaiDien)
            .FirstOrDefault()?.DuongDan;

        // Kiểm tra nhóm cây, tên khoa học và ảnh tải lên.
        await ValidateReferencesAsync(model);
        var uploadedImage = await ReadUploadedImageAsync(model.ImageFile);
        if (!ModelState.IsValid)
        {
            await SetGroupsAsync(model.MaNhom);
            return View("Form", model);
        }

        // Cập nhật thuộc tính thực thể và dấu thời gian chỉnh sửa (UTC).
        string? savedImagePath = null;

        try
        {
            savedImagePath = uploadedImage is null ? null : await PersistImageAsync(uploadedImage);
            var imageUrl = savedImagePath is null ? null : "/uploads/plants/" + Path.GetFileName(savedImagePath);
            await _plants.SaveAsync(model, cay, imageUrl, create: false);
            TempData["Success"] = uploadedImage is null
                ? "Đã cập nhật cây dược liệu trong SQL Server."
                : "Đã cập nhật cây dược liệu và ảnh hiển thị.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException exception)
        {
            DeleteUploadedFile(savedImagePath);
            _logger.LogError(exception, "Không thể cập nhật cây dược liệu có mã {MaCay}.", id);
            ModelState.AddModelError(string.Empty, "Không thể cập nhật cây. Vui lòng kiểm tra dữ liệu và kết nối cơ sở dữ liệu.");
        }
        catch (IOException exception)
        {
            DeleteUploadedFile(savedImagePath);
            _logger.LogError(exception, "Không thể lưu ảnh cho cây dược liệu có mã {MaCay}.", id);
            ModelState.AddModelError(string.Empty, "Không thể lưu ảnh lên máy chủ. Vui lòng thử lại.");
        }
        catch (UnauthorizedAccessException exception)
        {
            DeleteUploadedFile(savedImagePath);
            _logger.LogError(exception, "Ứng dụng không có quyền ghi ảnh cây có mã {MaCay}.", id);
            ModelState.AddModelError(string.Empty, "Máy chủ chưa được cấp quyền lưu ảnh. Vui lòng liên hệ quản trị viên.");
        }

        await SetGroupsAsync(model.MaNhom);
        return View("Form", model);
    }

    // === Xóa cây dược liệu ===

    // Chỉ xóa cây chưa được sử dụng trong dữ liệu nghiệp vụ.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, string? returnUrl = null)
    {
        try
        {
            var result = await _plants.DeleteAsync(id);
            if (result is null) return NotFound();
            if (result.Value.HasRelations)
            {
                TempData["Error"] = "Cây đang được dùng trong bài thuốc, vùng trồng, công dụng hoặc quy trình. Hãy cập nhật các liên kết trước khi xóa.";
            }
            else
            {
                foreach (var url in result.Value.Files)
                {
                    var name = Path.GetFileName(url);
                    if (url == "/uploads/plants/" + name && name.Length > 0)
                        DeleteUploadedFile(Path.Combine(_environment.WebRootPath, "uploads", "plants", name));
                }
                TempData["Success"] = $"Đã xóa cây dược liệu {result.Value.Name}.";
            }
        }
        catch (DbUpdateException exception)
        {
            _logger.LogError(exception, "Không thể xóa cây dược liệu có mã {MaCay}.", id);
            TempData["Error"] = "Không thể xóa cây đang có dữ liệu liên quan hoặc lịch sử giao dịch kho.";
        }

        // Ưu tiên quay lại trang cục bộ đã gọi thao tác xóa nếu có returnUrl hợp lệ.
        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }

        return RedirectToAction(nameof(Index));
    }

    // === Kiểm tra dữ liệu & ánh xạ mô hình ===

    // Nạp danh sách nhóm cây sắp xếp theo tên vào ViewBag.Groups cho thẻ select.
    private async Task SetGroupsAsync(int? selectedId = null)
    {
        ViewBag.Groups = new SelectList(
            await _plants.GroupsAsync(),
            "MaNhom",
            "TenNhom",
            selectedId);
    }

    // Kiểm tra nhóm cây có tồn tại và tên khoa học (nếu nhập) có bị trùng với cây khác hay không.
    private async Task ValidateReferencesAsync(CayDuocLieuFormVm model)
    {
        foreach (var (field, error) in await _plants.ValidateAsync(model))
            ModelState.AddModelError(field, error);
    }

    // Chuyển đổi thực thể CayDuocLieu sang ViewModel để hiển thị trên biểu mẫu chỉnh sửa.
    private static CayDuocLieuFormVm ToFormModel(CayDuocLieu entity) => new()
    {
        MaCay = entity.MaCay,
        MaNhom = entity.MaNhom,
        TenCay = entity.TenCay,
        TenKhoaHoc = entity.TenKhoaHoc,
        BoPhanDung = entity.BoPhanDung,
        Than = entity.Than,
        La = entity.La,
        Hoa = entity.Hoa,
        Qua = entity.Qua,
        Re = entity.Re,
        Canh = entity.Canh,
        MoTa = entity.MoTa,
        NguonThamKhao = entity.NguonThamKhao,
        CurrentImageUrl = entity.AnhCays
            .OrderByDescending(image => image.LaAnhDaiDien)
            .FirstOrDefault()?.DuongDan
    };

    // === Xử lý tệp ảnh tải lên ===

    // Đọc và xác thực tệp ảnh tải lên (không rỗng, tối đa 5 MB, đúng chữ ký định dạng JPG/PNG/WebP).
    private async Task<UploadedPlantImage?> ReadUploadedImageAsync(IFormFile? file)
    {
        if (file is null)
        {
            return null;
        }

        // Kiểm tra tệp ảnh có dữ liệu hay không.
        if (file.Length == 0)
        {
            ModelState.AddModelError(nameof(CayDuocLieuFormVm.ImageFile), "Tệp ảnh đang trống.");
            return null;
        }

        // Kiểm tra dung lượng khai báo không vượt quá giới hạn 5 MB.
        if (file.Length > MaxImageSizeBytes)
        {
            ModelState.AddModelError(nameof(CayDuocLieuFormVm.ImageFile), "Ảnh không được vượt quá 5 MB.");
            return null;
        }

        // Đọc toàn bộ luồng byte vào bộ nhớ đệm và kiểm tra lại dung lượng thực tế.
        await using var stream = file.OpenReadStream();
        using var buffer = new MemoryStream();
        await stream.CopyToAsync(buffer);
        if (buffer.Length > MaxImageSizeBytes)
        {
            ModelState.AddModelError(nameof(CayDuocLieuFormVm.ImageFile), "Ảnh không được vượt quá 5 MB.");
            return null;
        }

        // Nhận diện phần mở rộng thực tế dựa vào magic bytes đầu tệp.
        var content = buffer.ToArray();
        var extension = GetImageExtension(content);
        if (extension is null)
        {
            ModelState.AddModelError(nameof(CayDuocLieuFormVm.ImageFile), "Tệp phải là ảnh JPG, PNG hoặc WebP hợp lệ.");
            return null;
        }

        return new UploadedPlantImage(content, extension);
    }

    // Lưu tệp ảnh vào thư mục wwwroot/uploads/plants và thêm bản ghi AnhCay đại diện vào DbContext.
    private async Task<string> PersistImageAsync(UploadedPlantImage image)
    {
        var fileName = $"{Guid.NewGuid():N}{image.Extension}";
        var directory = Path.Combine(_environment.WebRootPath, "uploads", "plants");
        Directory.CreateDirectory(directory);

        var fullPath = Path.Combine(directory, fileName);
        await System.IO.File.WriteAllBytesAsync(fullPath, image.Content);


        return fullPath;
    }

    // Kiểm tra chữ ký byte đầu tệp (magic bytes) để xác định đúng định dạng PNG, JPG hoặc WebP.
    private static string? GetImageExtension(byte[] content)
    {
        // Chữ ký PNG: 89 50 4E 47 0D 0A 1A 0A.
        if (content.Length >= 8 && content.AsSpan(0, 8).SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }))
        {
            return ".png";
        }

        // Chữ ký JPEG: FF D8 FF.
        if (content.Length >= 3 && content[0] == 0xFF && content[1] == 0xD8 && content[2] == 0xFF)
        {
            return ".jpg";
        }

        // Chữ ký WebP: RIFF....WEBP.
        if (content.Length >= 12 &&
            content.AsSpan(0, 4).SequenceEqual("RIFF"u8) &&
            content.AsSpan(8, 4).SequenceEqual("WEBP"u8))
        {
            return ".webp";
        }

        return null;
    }

    // Xóa an toàn tệp ảnh trên đĩa (bỏ qua và ghi cảnh báo nếu gặp lỗi IO hoặc phân quyền).
    private void DeleteUploadedFile(string? path)
    {
        if (path is null)
        {
            return;
        }

        try
        {
            System.IO.File.Delete(path);
        }
        catch (IOException exception)
        {
            _logger.LogWarning(exception, "Không thể dọn ảnh tải lên tạm thời {ImagePath}.", path);
        }
        catch (UnauthorizedAccessException exception)
        {
            _logger.LogWarning(exception, "Không có quyền dọn ảnh tải lên tạm thời {ImagePath}.", path);
        }
    }

    // Bản ghi nội bộ chứa mảng byte nội dung và phần mở rộng đã xác thực của ảnh tải lên.
    private sealed record UploadedPlantImage(byte[] Content, string Extension);
}
