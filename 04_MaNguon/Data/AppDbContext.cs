using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using DuocLieuMVC.Models;

namespace DuocLieuMVC.Data;

// === NGỮ CẢNH CƠ SỞ DỮ LIỆU IDENTITY ===
// Lớp AppDbContext kế thừa IdentityDbContext<AppUser>, dùng để quản lý bảng tài khoản, vai trò và phân quyền ASP.NET Core Identity.
public class AppDbContext : IdentityDbContext<AppUser>
{
    // === HÀM KHỞI TẠO ===
    // Nhận cấu hình DbContextOptions được truyền từ Dependency Injection và chuyển tiếp cho lớp cha.
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }
}
