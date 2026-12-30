using Microsoft.AspNetCore.Identity;
using DuocLieuMVC.DAL;
using DuocLieuMVC.Models;

namespace DuocLieuMVC.Data;

// === LỚP KHỞI TẠO DỮ LIỆU MẪU CHO KHO IDENTITY ===
// Lớp tiện ích tĩnh chịu trách nhiệm tạo vai trò mặc định và tài khoản mẫu phục vụ kiểm thử.
public static class DbSeeder
{
    // === KHỞI TẠO DỮ LIỆU CƠ BẢN ===
    // Đảm bảo cơ sở dữ liệu Identity tồn tại, tạo các vai trò chuẩn và tùy chọn tạo tài khoản demo.
    public static async Task SeedAsync(IServiceProvider services, bool demoAccounts)
    {
        // Lấy dịch vụ quản lý vai trò và đảm bảo hai vai trò chuẩn "Admin", "User" luôn tồn tại.
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var roleName in new[] { "Admin", "User" })
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                var result = await roleManager.CreateAsync(new IdentityRole(roleName));
                if (!result.Succeeded && !await roleManager.RoleExistsAsync(roleName))
                    throw new InvalidOperationException($"Không tạo được vai trò {roleName}: {string.Join(", ", result.Errors.Select(error => error.Code))}");
            }
        }

        // Chỉ khởi tạo các tài khoản mẫu khi cờ demoAccounts được bật.
        if (demoAccounts)
        {
            var users = services.GetRequiredService<UserManager<AppUser>>();

            var accounts = services.GetRequiredService<IdentityAccountDal>();
            var config = services.GetRequiredService<IConfiguration>();
            await EnsureUserAsync(users, accounts, "admin@duoclieu.local", "Quản trị viên demo", config["DemoAccounts:AdminPassword"], "Admin");

            // Tạo hoặc đảm bảo tài khoản người dùng demo có vai trò User.
            await EnsureUserAsync(users, accounts, "user@duoclieu.local", "Người dùng demo", config["DemoAccounts:UserPassword"], "User");
        }
    }

    // === HÀM HỖ TRỢ ĐẢM BẢO TÀI KHOẢN VÀ VAI TRÒ ===
    // Kiểm tra tài khoản theo email; nếu chưa có thì tạo mới với mật khẩu chỉ định và gán vai trò tương ứng.
    private static async Task EnsureUserAsync(
        UserManager<AppUser> manager,
        IdentityAccountDal accounts,
        string email,
        string name,
        string? password,
        string role)
    {
        // Tìm kiếm tài khoản hiện có theo địa chỉ email.
        var user = await manager.FindByEmailAsync(email);
        if (user is null)
        {
            if (string.IsNullOrWhiteSpace(password)) return;
            // Khởi tạo đối tượng AppUser mới với trạng thái đã xác nhận email.
            user = new AppUser
            {
                UserName = email,
                Email = email,
                FullName = name,
                EmailConfirmed = true
            };

            // Tạo tài khoản mới kèm mật khẩu đã được mã hóa bởi Identity.
            var result = await accounts.CreateWithRoleAsync(user, password, role);
            if (!result.Succeeded)
            {
                // Ném ngoại lệ kèm danh sách chi tiết các lỗi nếu quá trình tạo tài khoản thất bại.
                throw new InvalidOperationException(string.Join("; ", result.Errors.Select(x => x.Description)));
            }
        }

        // Giữ nguyên quyền và mật khẩu của tài khoản đã tồn tại.
    }
}
