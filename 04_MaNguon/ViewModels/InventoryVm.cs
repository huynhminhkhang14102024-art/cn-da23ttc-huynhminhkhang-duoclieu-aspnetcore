using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DuocLieuMVC.ViewModels;

public sealed class InventoryEntryVm
{
    [Range(1, int.MaxValue, ErrorMessage = "Chọn một cây dược liệu.")]
    public int PlantId { get; set; }

    [Required(ErrorMessage = "Chọn loại giao dịch.")]
    [RegularExpression("^(in|out)$", ErrorMessage = "Loại giao dịch không hợp lệ.")]
    public string Direction { get; set; } = "in";

    [Range(typeof(decimal), "0.001", "999999999.999", ErrorMessage = "Nhập số lượng kg dương trong giới hạn cho phép.")]
    public decimal Quantity { get; set; }

    [StringLength(250)]
    public string? Note { get; set; }

    public Guid RequestId { get; set; } = Guid.NewGuid();
}

public sealed record InventoryBalanceVm(int PlantId, string PlantName, [property: Precision(28, 3)] decimal Balance);
public sealed record InventoryMovementVm(long Id, string PlantName, [property: Precision(12, 3)] decimal Quantity, string Operator, string? Note, DateTime CreatedAtUtc);
public sealed record InventoryPageVm(
    bool Installed,
    InventoryEntryVm Entry,
    IReadOnlyList<SelectListItem> Plants,
    IReadOnlyList<InventoryBalanceVm> Balances,
    IReadOnlyList<InventoryMovementVm> Movements);
