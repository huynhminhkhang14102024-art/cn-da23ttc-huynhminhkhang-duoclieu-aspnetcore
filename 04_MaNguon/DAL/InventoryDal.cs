using DuocLieuMVC.Data.DatabaseFirst;
using DuocLieuMVC.ViewModels;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace DuocLieuMVC.DAL;

public sealed class InventoryDal(DuocLieuDbContext db)
{
    public async Task<bool> IsInstalledAsync() =>
        await db.Database.SqlQuery<int>($"""
            SELECT CASE WHEN OBJECT_ID(N'dbo.GiaoDichKho', N'U') IS NOT NULL
                         AND OBJECT_ID(N'dbo.GhiGiaoDichKho', N'P') IS NOT NULL
                        THEN 1 ELSE 0 END AS [Value]
            """).SingleAsync() == 1;

    public Task<List<SelectListItem>> PlantsAsync() => db.CayDuocLieus.AsNoTracking()
        .OrderBy(plant => plant.TenCay)
        .Select(plant => new SelectListItem(plant.TenCay, plant.MaCay.ToString()))
        .ToListAsync();

    public Task<List<InventoryBalanceVm>> BalancesAsync() => db.Database.SqlQuery<InventoryBalanceVm>($"""
        SELECT c.MaCay AS PlantId, c.TenCay AS PlantName,
               CAST(COALESCE(SUM(g.SoLuongKg), 0) AS decimal(28,3)) AS Balance
        FROM dbo.CayDuocLieu c
        LEFT JOIN dbo.GiaoDichKho g ON g.MaCay = c.MaCay
        GROUP BY c.MaCay, c.TenCay
        ORDER BY c.TenCay, c.MaCay
        """).ToListAsync();

    public Task<List<InventoryMovementVm>> MovementsAsync() => db.Database.SqlQuery<InventoryMovementVm>($"""
        SELECT TOP (50) g.MaGiaoDich AS Id, c.TenCay AS PlantName, g.SoLuongKg AS Quantity,
                        g.NguoiLap AS Operator, g.GhiChu AS Note, g.NgayLapUtc AS CreatedAtUtc
        FROM dbo.GiaoDichKho g
        INNER JOIN dbo.CayDuocLieu c ON c.MaCay = g.MaCay
        ORDER BY g.MaGiaoDich DESC
        """).ToListAsync();

    public async Task<int> RecordAsync(InventoryEntryVm entry, string operatorName, decimal signedQuantity)
    {
        var quantity = new SqlParameter("@quantity", SqlDbType.Decimal)
        {
            Precision = 12,
            Scale = 3,
            Value = signedQuantity
        };
        var result = await db.Database.SqlQuery<int>($"""
            EXEC dbo.GhiGiaoDichKho {entry.RequestId}, {entry.PlantId}, {quantity}, {operatorName}, {entry.Note}
            """).ToListAsync();
        return result.Single();
    }
}
