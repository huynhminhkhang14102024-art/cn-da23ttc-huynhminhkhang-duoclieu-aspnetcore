using DuocLieuMVC.Data;
using DuocLieuMVC.Models;
using Microsoft.AspNetCore.Identity;

namespace DuocLieuMVC.DAL;

public sealed class IdentityAccountDal(AppDbContext db, UserManager<AppUser> users)
{
    // Hai thao tác của Identity cùng dùng AppDbContext. Nếu gán vai trò lỗi,
    // giao dịch được hoàn tác để không để lại tài khoản đăng ký dở dang.
    public async Task<IdentityResult> CreateWithRoleAsync(AppUser user, string password, string role)
    {
        await using var transaction = await db.Database.BeginTransactionAsync();
        var result = await users.CreateAsync(user, password);
        if (result.Succeeded) result = await users.AddToRoleAsync(user, role);
        if (result.Succeeded) await transaction.CommitAsync();
        return result;
    }
}
