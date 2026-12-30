using DuocLieuMVC.DAL;
using DuocLieuMVC.ViewModels;

namespace DuocLieuMVC.BLL;

public sealed class InventoryBll(InventoryDal dal)
{
    public async Task<InventoryPageVm> GetPageAsync(InventoryEntryVm entry)
    {
        if (!await dal.IsInstalledAsync())
            return new InventoryPageVm(false, entry, [], [], []);

        return new InventoryPageVm(true, entry,
            await dal.PlantsAsync(), await dal.BalancesAsync(), await dal.MovementsAsync());
    }

    public async Task<string?> RecordAsync(InventoryEntryVm entry, string operatorName)
    {
        if (entry.RequestId == Guid.Empty) return "Phiếu không hợp lệ. Hãy tải lại trang.";
        if (decimal.Round(entry.Quantity, 3) != entry.Quantity)
            return "Số lượng chỉ được có tối đa ba chữ số sau dấu thập phân.";
        if (!await dal.IsInstalledAsync()) return "Kho chưa được khởi tạo.";

        return await dal.RecordAsync(entry, operatorName, entry.Direction == "out" ? -entry.Quantity : entry.Quantity) switch
        {
            0 or 2 => null,
            1 => "Cây dược liệu không còn trong danh mục.",
            3 => "Số lượng xuất vượt quá tồn kho.",
            _ => "Không thể ghi giao dịch kho."
        };
    }
}
