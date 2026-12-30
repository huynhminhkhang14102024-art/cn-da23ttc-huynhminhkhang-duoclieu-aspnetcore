using DuocLieuMVC.BLL;
using DuocLieuMVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DuocLieuMVC.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
[AutoValidateAntiforgeryToken]
public class InventoryController(InventoryBll inventory) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index() => View(await inventory.GetPageAsync(new InventoryEntryVm()));

    [HttpPost]
    public async Task<IActionResult> Record([Bind(Prefix = "Entry")] InventoryEntryVm entry)
    {
        if (ModelState.IsValid)
        {
            var error = await inventory.RecordAsync(entry, User.Identity?.Name ?? "Admin");
            if (error is null)
            {
                TempData["Success"] = "Phiếu kho đã được ghi nhận.";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError(string.Empty, error);
        }
        return View(nameof(Index), await inventory.GetPageAsync(entry));
    }
}
