using DuocLieuMVC.BLL;
using DuocLieuMVC.Models.DatabaseFirst;
using DuocLieuMVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DuocLieuMVC.Areas.Admin.Controllers;

// Controller quản trị chung (CRUD) cho các danh mục dữ liệu trong SQL Server (nhóm cây, bệnh, công dụng, bài thuốc, tác dụng phụ, vùng trồng, quy trình canh tác).
[Area("Admin")]
[Authorize(Roles = "Admin")]
public class DatabaseCatalogsController : Controller
{
    // === Hằng số, từ điển danh mục & phụ thuộc ===

    // Ánh xạ khóa danh mục (không phân biệt hoa thường) sang tên hiển thị tiếng Việt.
    private static readonly Dictionary<string, string> CatalogTitles = new(StringComparer.OrdinalIgnoreCase)
    {
        ["groups"] = "Nhóm cây",
        ["diseases"] = "Bệnh",
        ["uses"] = "Công dụng cây",
        ["remedies"] = "Bài thuốc",
        ["sideeffects"] = "Tác dụng phụ",
        ["regions"] = "Vùng trồng",
        ["processes"] = "Quy trình canh tác"
    };

    // Ngữ cảnh cơ sở dữ liệu Entity Framework và bộ ghi nhật ký lỗi.
    private readonly AdminCatalogBll _catalogs;
    private readonly ILogger<DatabaseCatalogsController> _logger;

    // Tiêm DbContext và ILogger qua hàm khởi tạo.
    public DatabaseCatalogsController(AdminCatalogBll db, ILogger<DatabaseCatalogsController> logger)
    {
        _catalogs = db;
        _logger = logger;
    }

    // === Danh sách & tìm kiếm danh mục ===

    // Hiển thị bảng danh sách bản ghi theo loại danh mục và từ khóa tìm kiếm tùy chọn.
    [HttpGet]
    public async Task<IActionResult> Index(string catalog, string? q)
    {
        // Chuẩn hóa và kiểm tra khóa danh mục có hợp lệ hay không.
        if (!TryNormalizeCatalog(catalog, out var key))
        {
            return NotFound();
        }

        // Lưu danh mục đang hoạt động để làm nổi bật menu điều hướng trong layout quản trị.
        ViewData["ActiveCatalog"] = key;

        var rows = await _catalogs.SearchAsync(key, q);
        // Đóng gói dữ liệu vào ViewModel trang danh sách và trả về View.
        return View(new DatabaseCatalogIndexVm
        {
            Catalog = key,
            Title = CatalogTitles[key],
            Query = q ?? string.Empty,
            Rows = rows
        });
    }

    // === Thêm mới bản ghi danh mục ===

    // Hiển thị biểu mẫu thêm mới bản ghi cho danh mục được chỉ định.
    [HttpGet]
    public async Task<IActionResult> Create(string catalog)
    {
        // Kiểm tra tính hợp lệ của khóa danh mục.
        if (!TryNormalizeCatalog(catalog, out var key))
        {
            return NotFound();
        }

        // Đánh dấu danh mục đang mở và khởi tạo mô hình biểu mẫu rỗng.
        ViewData["ActiveCatalog"] = key;
        var model = new DatabaseCatalogFormVm { Catalog = key };

        // Nạp các danh sách chọn liên quan (cây, bệnh, bài thuốc, tác dụng phụ).
        await SetLookupsAsync(model);
        ViewBag.Title = "Thêm " + CatalogTitles[key].ToLowerInvariant();
        return View("Form", model);
    }

    // Tiếp nhận dữ liệu POST từ biểu mẫu thêm mới và lưu vào cơ sở dữ liệu.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromForm] DatabaseCatalogFormVm model)
    {
        return await SaveAsync(model, isEdit: false);
    }

    // === Chỉnh sửa bản ghi danh mục ===

    // Hiển thị biểu mẫu chỉnh sửa cho bản ghi hiện có theo danh mục và mã định danh.
    [HttpGet]
    public async Task<IActionResult> Edit(string catalog, int id)
    {
        // Kiểm tra tính hợp lệ của khóa danh mục.
        if (!TryNormalizeCatalog(catalog, out var key))
        {
            return NotFound();
        }

        ViewData["ActiveCatalog"] = key;

        // Tìm bản ghi cần sửa và ánh xạ sang ViewModel biểu mẫu.
        var model = await _catalogs.FindFormAsync(key, id);
        if (model is null)
        {
            return NotFound();
        }

        // Nạp dữ liệu danh sách tham chiếu cho các trường chọn.
        await SetLookupsAsync(model);
        ViewBag.Title = "Sửa " + CatalogTitles[key].ToLowerInvariant();
        return View("Form", model);
    }

    // Tiếp nhận dữ liệu POST từ biểu mẫu chỉnh sửa và cập nhật bản ghi.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromRoute] int id, [FromForm] DatabaseCatalogFormVm model)
    {
        // Đảm bảo mã trên đường dẫn khớp với mã trong biểu mẫu gửi lên.
        if (id != model.Id)
        {
            return BadRequest();
        }

        return await SaveAsync(model, isEdit: true);
    }

    // === Xóa bản ghi danh mục ===

    // Xóa một bản ghi khỏi danh mục nếu không còn bị bảng khác tham chiếu.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string catalog, int id)
    {
        // Kiểm tra khóa danh mục hợp lệ.
        if (!TryNormalizeCatalog(catalog, out var key))
        {
            return NotFound();
        }

        // Thực thi lệnh xóa xuống SQL Server và xử lý ngoại lệ ràng buộc dữ liệu nếu có.
        try
        {
            var result = await _catalogs.DeleteAsync(key, id);
            if (!result.Found) return NotFound();
            if (result.Error is not null) return DeleteBlocked(key, result.Error);
            TempData["Success"] = "Đã xóa bản ghi khỏi danh mục SQL Server.";
        }
        catch (DbUpdateException exception)
        {
            _logger.LogError(exception, "Không thể xóa bản ghi {Id} thuộc danh mục {Catalog}.", id, key);
            TempData["Error"] = "Không thể xóa bản ghi do dữ liệu liên quan. Hãy tải lại trang và kiểm tra quan hệ.";
        }

        return RedirectToAction(nameof(Index), new { catalog = key });
    }

    // === Xử lý lưu dữ liệu chung ===

    // Thực hiện kiểm tra hợp lệ, ánh xạ dữ liệu và lưu (thêm mới hoặc cập nhật) cho mọi danh mục.
    private async Task<IActionResult> SaveAsync(DatabaseCatalogFormVm model, bool isEdit)
    {
        // Chuẩn hóa khóa danh mục từ dữ liệu biểu mẫu.
        if (!TryNormalizeCatalog(model.Catalog, out var key))
        {
            return NotFound();
        }

        ViewData["ActiveCatalog"] = key;
        model.Catalog = key;

        // Ở chế độ chỉnh sửa, mã bản ghi bắt buộc phải dương.
        if (isEdit && model.Id <= 0)
        {
            return BadRequest();
        }

        // Kiểm tra các quy tắc nghiệp vụ riêng của từng danh mục.
        foreach (var (field, error) in await _catalogs.ValidateFormAsync(model, key))
            ModelState.AddModelError(field, error);
        if (!ModelState.IsValid)
        {
            await SetLookupsAsync(model);
            ViewBag.Title = (isEdit ? "Sửa " : "Thêm ") + CatalogTitles[key].ToLowerInvariant();
            return View("Form", model);
        }

        try
        {
            // Khởi tạo hoặc nạp thực thể hiện có và gán lại các trường dữ liệu theo từng danh mục.
            if (!await _catalogs.SaveAsync(model, isEdit)) return NotFound();
            TempData["Success"] = "Đã lưu dữ liệu " + CatalogTitles[key] + " vào SQL Server.";
            return RedirectToAction(nameof(Index), new { catalog = key });
        }
        catch (DbUpdateException exception)
        {
            // Ghi nhật ký lỗi và hiển thị thông báo trên biểu mẫu để người dùng kiểm tra lại.
            _logger.LogError(exception, "Không thể lưu danh mục {Catalog}, bản ghi {Id}.", key, model.Id);
            ModelState.AddModelError(string.Empty, "Không thể lưu dữ liệu. Kiểm tra giá trị trùng, quan hệ và kết nối cơ sở dữ liệu.");
            await SetLookupsAsync(model);
            ViewBag.Title = (isEdit ? "Sửa " : "Thêm ") + CatalogTitles[key].ToLowerInvariant();
            return View("Form", model);
        }
    }
    // Nạp các danh sách dữ liệu tham chiếu vào ViewBag để hiển thị dropdown và checkbox trên biểu mẫu.
    private async Task SetLookupsAsync(DatabaseCatalogFormVm model)
    {
        var (plants, diseases, remedies, sideEffects) = await _catalogs.GetLookupsAsync();
        ViewBag.Plants = new SelectList(plants, "MaCay", "TenCay", model.PlantId);
        ViewBag.Diseases = new SelectList(diseases, "MaBenh", "TenBenh", model.DiseaseId);
        ViewBag.PlantOptions = plants;
        ViewBag.DiseaseOptions = diseases;
        ViewBag.RemedyOptions = remedies;
        ViewBag.SideEffectOptions = sideEffects;
    }
    // Gán thông báo lỗi khi bị chặn xóa và chuyển hướng về danh sách danh mục tương ứng.
    private IActionResult DeleteBlocked(string catalog, string message)
    {
        TempData["Error"] = message;
        return RedirectToAction(nameof(Index), new { catalog });
    }

    // Chuẩn hóa tên danh mục sang chữ thường và kiểm tra có tồn tại trong từ điển CatalogTitles hay không.
    private static bool TryNormalizeCatalog(string? catalog, out string key)
    {
        key = catalog?.Trim().ToLowerInvariant() ?? string.Empty;
        return CatalogTitles.ContainsKey(key);
    }
}
