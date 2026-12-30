using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using DuocLieuMVC.BLL;
using DuocLieuMVC.DAL;
using DuocLieuMVC.Data;
using DuocLieuMVC.Data.DatabaseFirst;
using DuocLieuMVC.Models;
using DuocLieuMVC.Services;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;

// === KHỞI TẠO ỨNG DỤNG WEB ASP.NET CORE ===
// Tạo bộ xây dựng ứng dụng web từ tham số dòng lệnh và cấu hình mặc định (appsettings.json, biến môi trường...).
var builder = WebApplication.CreateBuilder(args);
var requireHttps = builder.Configuration.GetValue<bool>("Security:RequireHttps");

// === CẤU HÌNH CƠ SỞ DỮ LIỆU IDENTITY (QUẢN LÝ TÀI KHOẢN VÀ PHÂN QUYỀN) ===
// Identity và module cũ giữ provider riêng để không đụng schema SQL Server Database First.
var identityProvider = builder.Configuration["IdentityDatabase:Provider"] ?? "Sqlite";

// Chọn chuỗi kết nối tương ứng với loại hệ quản trị CSDL được khai báo cho kho Identity.
var identityConnection = identityProvider.ToLowerInvariant() switch
{
    "mysql" => builder.Configuration.GetConnectionString("MySql"),
    "sqlserver" => builder.Configuration.GetConnectionString("AppSqlServer"),
    "sqlite" => builder.Configuration.GetConnectionString("Sqlite"),
    _ => throw new InvalidOperationException("IdentityDatabase:Provider chỉ hỗ trợ Sqlite, MySql hoặc SqlServer.")
};

// Kiểm tra chuỗi kết nối Identity có hợp lệ hay không trước khi đăng ký DbContext.
if (string.IsNullOrWhiteSpace(identityConnection))
{
    throw new InvalidOperationException("Chưa cấu hình chuỗi kết nối cho kho Identity.");
}

// Đăng ký AppDbContext phục vụ lưu trữ người dùng, vai trò và thông tin xác thực ASP.NET Core Identity.
builder.Services.AddDbContext<AppDbContext>(options =>
{
    if (identityProvider.Equals("MySql", StringComparison.OrdinalIgnoreCase))
    {
        // Sử dụng MySQL phiên bản 8.0.36 làm kho lưu trữ Identity.
        options.UseMySql(identityConnection, new MySqlServerVersion(new Version(8, 0, 36)));
    }
    else if (identityProvider.Equals("SqlServer", StringComparison.OrdinalIgnoreCase))
    {
        // Sử dụng SQL Server làm kho lưu trữ Identity.
        options.UseSqlServer(identityConnection);
    }
    else
    {
        // Mặc định sử dụng SQLite làm kho lưu trữ Identity.
        options.UseSqlite(identityConnection);
    }
});

// === CẤU HÌNH CƠ SỞ DỮ LIỆU NGHIỆP VỤ (SQL SERVER DATABASE FIRST) ===
// Context Database First đọc/ghi các bảng nghiệp vụ hiện có bằng SQL Server.
var provider = builder.Configuration["Database:Provider"] ?? "SqlServer";

// Xác nhận provider dữ liệu nghiệp vụ bắt buộc phải là SqlServer.
if (!provider.Equals("SqlServer", StringComparison.OrdinalIgnoreCase))
{
    throw new InvalidOperationException("Database:Provider phải là SqlServer cho dữ liệu Database First.");
}

// Lấy chuỗi kết nối SQL Server từ tệp cấu hình; ném ngoại lệ nếu chưa khai báo.
var duocLieuConnection = builder.Configuration.GetConnectionString("SqlServer")
    ?? throw new InvalidOperationException("Chưa cấu hình ConnectionStrings:SqlServer.");

var sqlSettings = new SqlConnectionStringBuilder(duocLieuConnection);
if (builder.Configuration.GetValue<bool>("Database:AllowLegacyLocalDatabase")
    && builder.Configuration.GetValue<bool>("Database:VerifyConnectionOnStartup")
    && sqlSettings.DataSource.Equals(@"localhost\SQLEXPRESS", StringComparison.OrdinalIgnoreCase)
    && sqlSettings.InitialCatalog.Equals("QuanLyCayDuocLieu", StringComparison.Ordinal))
{
    await using var probe = new DuocLieuDbContext(
        new DbContextOptionsBuilder<DuocLieuDbContext>().UseSqlServer(duocLieuConnection).Options);
    if (!await probe.Database.CanConnectAsync())
    {
        sqlSettings.InitialCatalog = "QuanLyCayDuocLieu.";
        await using var legacyProbe = new DuocLieuDbContext(
            new DbContextOptionsBuilder<DuocLieuDbContext>().UseSqlServer(sqlSettings.ConnectionString).Options);
        if (await legacyProbe.Database.CanConnectAsync())
            duocLieuConnection = sqlSettings.ConnectionString;
    }
}

// Đăng ký DuocLieuDbContext kết nối trực tiếp tới cơ sở dữ liệu dược liệu trên SQL Server.
builder.Services.AddDbContext<DuocLieuDbContext>(options => options.UseSqlServer(duocLieuConnection));

// === ĐĂNG KÝ CÁC DỊCH VỤ MÔ HÌNH 3 LỚP (DAL -> BLL -> UI) ===
// Tầng dữ liệu (DAL - Data Access Layer): thực thi truy vấn SQL Server và các phép JOIN bảng
builder.Services.AddScoped<IdentityAccountDal>();
builder.Services.AddScoped<AccountBll>();
builder.Services.AddSingleton<AccountEmailSender>();
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("account-email", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(1) }));
});
builder.Services.AddScoped<AdminDashboardDal>();
builder.Services.AddScoped<AdminDashboardBll>();
builder.Services.AddScoped<AdminPlantDal>();
builder.Services.AddScoped<AdminPlantBll>();
builder.Services.AddScoped<AdminCatalogDal>();
builder.Services.AddScoped<AdminCatalogBll>();
builder.Services.AddScoped<InventoryDal>();
builder.Services.AddScoped<InventoryBll>();
builder.Services.AddScoped<IBaiThuocDal, BaiThuocDal>();
builder.Services.AddScoped<IBenhDal, BenhDal>();
builder.Services.AddScoped<IVungTrongDal, VungTrongDal>();
builder.Services.AddScoped<IQuyTrinhDal, QuyTrinhDal>();
builder.Services.AddScoped<ICongDungDal, CongDungDal>();
builder.Services.AddScoped<ICayDuocLieuDal, CayDuocLieuDal>();

// Tầng nghiệp vụ (BLL - Business Logic Layer): xử lý logic, tổng hợp số liệu và ánh xạ ViewModel cho Controller
builder.Services.AddScoped<IBaiThuocBll, BaiThuocBll>();
builder.Services.AddScoped<IBenhBll, BenhBll>();
builder.Services.AddScoped<IVungTrongBll, VungTrongBll>();
builder.Services.AddScoped<IQuyTrinhBll, QuyTrinhBll>();
builder.Services.AddScoped<ICongDungBll, CongDungBll>();
builder.Services.AddScoped<ICayDuocLieuBll, CayDuocLieuBll>();

// === CẤU HÌNH XÁC THỰC IDENTITY VÀ CHÍNH SÁCH MẬT KHẨU ===
// Thiết lập dịch vụ ASP.NET Core Identity sử dụng thực thể AppUser và vai trò IdentityRole.
builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
{
    // Chính sách độ mạnh mật khẩu bắt buộc có ít nhất 8 ký tự gồm chữ hoa, chữ thường, số và ký tự đặc biệt.
    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = true;

    // Yêu cầu địa chỉ email phải là duy nhất trong hệ thống.
    options.User.RequireUniqueEmail = true;

    options.SignIn.RequireConfirmedEmail = false;

    // Khóa tạm thời tài khoản trong 10 phút nếu đăng nhập sai liên tiếp 5 lần.
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10);
    options.Lockout.MaxFailedAccessAttempts = 5;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

// === CẤU HÌNH COOKIE XÁC THỰC ===
// Tùy chỉnh đường dẫn chuyển hướng, tên cookie và các cờ bảo mật cho phiên đăng nhập.
builder.Services.ConfigureApplicationCookie(options =>
{
    // Đường dẫn chuyển hướng khi người dùng chưa đăng nhập hoặc không đủ quyền truy cập.
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";

    options.Events.OnRedirectToLogin = context =>
    {
        var request = context.Request;
        if (HttpMethods.IsPost(request.Method)
            && string.Equals(request.RouteValues["controller"] as string, "YeuThich", StringComparison.OrdinalIgnoreCase))
        {
            // Phiên hết hạn: sau đăng nhập mở một trang GET, không phát lại yêu cầu ghi cũ.
            var destination = string.Equals(request.RouteValues["action"] as string, "Toggle", StringComparison.OrdinalIgnoreCase)
                && int.TryParse(request.RouteValues["id"]?.ToString(), out var plantId)
                ? $"/CayDuocLieu/Details/{plantId}"
                : "/YeuThich";
            var returnUrl = request.PathBase.Add(new PathString(destination)).ToString();
            var loginUrl = request.PathBase.Add(context.Options.LoginPath).ToString();
            context.Response.Redirect(loginUrl + QueryString.Create(context.Options.ReturnUrlParameter, returnUrl));
            return Task.CompletedTask;
        }

        context.Response.Redirect(context.RedirectUri);
        return Task.CompletedTask;
    };

    // Thiết lập tên và thuộc tính bảo mật cho cookie xác thực.
    options.Cookie.Name = "DuocLieu.Auth";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = requireHttps ? CookieSecurePolicy.Always : CookieSecurePolicy.SameAsRequest;

    // Thời hạn phiên đăng nhập 8 giờ và tự động gia hạn khi người dùng còn hoạt động.
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;
});

// === CẤU HÌNH DATA PROTECTION (LƯU TRỮ KHÓA MÃ HÓA COOKIE) ===
// Khóa mã hóa cookie được lưu ngoài wwwroot, tránh mất phiên khi tạo lại container.
// Chỉ dùng storage cục bộ cho bản demo một máy. Production cần kho key bảo mật riêng.
var keyPath = Path.Combine(builder.Environment.ContentRootPath, "App_Data", "keys");

// Đảm bảo thư mục lưu khóa tồn tại trước khi đăng ký DataProtection.
Directory.CreateDirectory(keyPath);

// Cấu hình lưu khóa mã hóa Data Protection xuống hệ thống tệp cục bộ.
builder.Services.AddDataProtection().PersistKeysToFileSystem(new DirectoryInfo(keyPath));

// === CẤU HÌNH SESSION, MVC VÀ CHÍNH SÁCH PHÂN QUYỀN ===
// Đăng ký bộ nhớ đệm phân tán trong RAM để phục vụ lưu trữ dữ liệu Session.
builder.Services.AddDistributedMemoryCache();

// Thiết lập tùy chọn cho Session (dùng cho danh sách dược liệu yêu thích và trạng thái phiên).
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.Name = "DuocLieu.Session";
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = requireHttps ? CookieSecurePolicy.Always : CookieSecurePolicy.SameAsRequest;
});

// Đăng ký hỗ trợ mô hình MVC (Controllers và Razor Views).
builder.Services.AddControllersWithViews();

// Cấu hình chính sách phân quyền mặc định: yêu cầu người dùng đã đăng nhập trừ các action gắn [AllowAnonymous].
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

// === XÂY DỰNG ỨNG DỤNG VÀ CẤU HÌNH MIDDLEWARE PIPELINE ===
var app = builder.Build();

// Trong môi trường không phải phát triển, bật trang xử lý lỗi chung và giao thức bảo mật HSTS.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Phục vụ tệp tĩnh trong thư mục wwwroot (CSS, JS, hình ảnh...).
if (requireHttps)
{
    app.UseHttpsRedirection();
}
app.Use((context, next) =>
{
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    return next(context);
});
app.UseStaticFiles();

// Kích hoạt cơ chế định tuyến URL tới các Controller/Action tương ứng.
app.UseRouting();
app.UseRateLimiter();

// Kích hoạt middleware quản lý Session trước các bước xác thực/phân quyền.
app.UseSession();

// Kích hoạt middleware xác thực danh tính người dùng từ cookie.
app.UseAuthentication();

// Kích hoạt middleware kiểm tra quyền truy cập theo chính sách và vai trò.
app.UseAuthorization();

// === ĐỊNH NGHĨA CÁC ROUTE ĐIỀU HƯỚNG ===
// Trình tự Areas trước route mặc định để tránh xung đột định tuyến.
// Route bí danh chuyển hướng đường dẫn đăng nhập khu vực Admin về AccountController gốc.
app.MapControllerRoute(
    "admin-login-alias",
    "Admin/Account/Login",
    new { area = "", controller = "Account", action = "Login" });

// Route dành riêng cho khu vực quản trị (Area = Admin).
app.MapControllerRoute(
    "admin",
    "Admin/{controller=Dashboard}/{action=Index}/{id?}",
    new { area = "Admin" });

// Route mặc định cho khu vực người dùng thông thường.
app.MapControllerRoute(
    "default",
    "{controller=Home}/{action=Index}/{id?}");

// === KIỂM TRA KẾT NỐI SQL SERVER KHI KHỞI ĐỘNG ===
// Kiểm tra SQL Server bằng các thao tác chỉ đọc; không tạo schema hoặc sửa dữ liệu database nghiệp vụ.
if (app.Configuration.GetValue<bool>("Database:VerifyConnectionOnStartup"))
{
    // Tạo scope dịch vụ bất đồng bộ để lấy DuocLieuDbContext.
    await using var scope = app.Services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<DuocLieuDbContext>();

    // Thử kiểm tra khả năng kết nối tới máy chủ SQL Server.
    if (!await db.Database.CanConnectAsync())
    {
        throw new InvalidOperationException("Không kết nối được SQL Server theo ConnectionStrings:SqlServer.");
    }

    // Đếm tổng số bản ghi cây dược liệu hiện có để xác nhận truy vấn bảng thành công.
    var plantCount = await db.CayDuocLieus.CountAsync();

    // Lấy thông tin bản ghi cây dược liệu đầu tiên (không theo dõi thay đổi) để ghi log kiểm chứng.
    var samplePlant = await db.CayDuocLieus.AsNoTracking()
        .OrderBy(cay => cay.MaCay)
        .Select(cay => new { cay.MaCay, cay.TenCay })
        .FirstOrDefaultAsync();

    // Ghi nhật ký thông báo kết nối thành công cùng số liệu kiểm tra nhanh.
    app.Logger.LogInformation(
        "Kết nối SQL Server thành công. dbo.CayDuocLieu có {PlantCount} bản ghi; bản ghi đầu: {PlantId} - {PlantName}.",
        plantCount,
        samplePlant?.MaCay,
        samplePlant?.TenCay ?? "(bảng chưa có dữ liệu)");
}

// === KHỞI TẠO DỮ LIỆU MẪU CHO KHO IDENTITY (SQLITE) ===
// Seeder chỉ dùng cho kho SQLite của Identity; tuyệt đối không gọi EnsureCreated trên database Database First.
if (identityProvider.Equals("Sqlite", StringComparison.OrdinalIgnoreCase))
{
    // Tạo scope tạm thời để thực thi việc khởi tạo vai trò và tài khoản demo (nếu bật trong môi trường Development).
    using var scope = app.Services.CreateScope();
    await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreatedAsync();
    await DbSeeder.SeedAsync(
        scope.ServiceProvider,
        app.Environment.IsDevelopment() && app.Configuration.GetValue<bool>("SeedDemoAccounts"));
}

// === CHẠY ỨNG DỤNG WEB ===
// Bắt đầu lắng nghe và xử lý các yêu cầu HTTP đến ứng dụng.
app.Run();
