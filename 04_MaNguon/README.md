# Dược Mộc — Hướng dẫn cài đặt và sử dụng

Dược Mộc là website ASP.NET Core MVC dùng SQL Server cho danh mục cây, tra cứu và kho. Tài khoản đăng nhập được lưu riêng bằng ASP.NET Core Identity trên SQLite.

## 1. Chuẩn bị

- Máy Windows có **.NET 8 SDK**, **SQL Server Express** và **SQL Server Management Studio (SSMS)** hoặc công cụ dòng lệnh **sqlcmd**.
- Nếu dùng Visual Studio, cài workload **ASP.NET and web development**.
- Giải nén toàn bộ dự án, giữ các thư mục `Database` và `wwwroot`. Mở PowerShell trong thư mục chứa `DuocLieuMVC.csproj`.

Kiểm tra công cụ đã cài:

```powershell
dotnet --list-sdks
dotnet --list-runtimes
Get-Service -Name 'MSSQL$SQLEXPRESS'
sqlcmd -?
```

Khi chạy, máy cần các runtime `Microsoft.NETCore.App 8.0.x` và `Microsoft.AspNetCore.App 8.0.x`. Nếu dịch vụ SQL Server đang dừng, có thể mở **Services** và khởi động **SQL Server (SQLEXPRESS)**. Nếu đã cài SQL Server bằng tên instance khác, dùng đúng tên đó ở các bước bên dưới.

## 2. Chuẩn bị cơ sở dữ liệu

### Cài mới từ mã nguồn

Kết nối SSMS đến `localhost\SQLEXPRESS` bằng **Windows Authentication**. Chạy `QuanLyCayDuocLieu_hoanchinh.sql` trước để tạo database `QuanLyCayDuocLieu`. Sau đó chọn database vừa tạo trong SSMS và chạy các script `Database` theo thứ tự bên dưới. Có thể dùng PowerShell để thực hiện cùng các bước:

```powershell
$instance = 'localhost\SQLEXPRESS'
$db = 'QuanLyCayDuocLieu'

sqlcmd -S $instance -E -C -b -f 65001 -i '.\QuanLyCayDuocLieu_hoanchinh.sql'
sqlcmd -S $instance -E -C -b -f 65001 -d $db -i '.\Database\Kho.sql'
sqlcmd -S $instance -E -C -b -f 65001 -d $db -i '.\Database\BoSungCayDuocLieu.sql'
sqlcmd -S $instance -E -C -b -f 65001 -d $db -i '.\Database\BoSungCayThanGo.sql'
```

Chạy từng lệnh và xử lý lỗi trước khi chuyển sang lệnh tiếp theo. Nếu chỉ cài SSMS, mở và chạy các tệp SQL theo đúng thứ tự trên.

Bộ script trên đã được kiểm tra trên database mới và tạo 49 cây mẫu cùng bảng giao dịch kho. Để mang nguyên bộ **87 cây**, các ảnh đã gắn và dữ liệu nhập trên máy đang sử dụng sang máy khác, hãy sao lưu database nghiệp vụ hiện tại thành tệp `.bak`, khôi phục tệp đó bằng **Restore Database** trong SSMS và chép kèm `wwwroot`. Muốn mang theo tài khoản đã có, dừng web trước khi sao chép tệp SQLite `duoclieu.db`.

### Kết nối database đã có

Cấu hình mặc định trỏ đến `localhost\SQLEXPRESS`, database `QuanLyCayDuocLieu`. Máy dùng bản dữ liệu cũ có thể có database tên **`QuanLyCayDuocLieu.`**, với dấu chấm ở cuối. Nếu máy có cả hai database, chỉ rõ database muốn sử dụng. Ví dụ dưới đây chọn bản có dấu chấm:

```powershell
dotnet user-secrets set 'ConnectionStrings:SqlServer' 'Server=localhost\SQLEXPRESS;Database=QuanLyCayDuocLieu.;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=True'
```

Với instance hoặc database khác, thay giá trị `Server` và `Database` tương ứng. Cấu hình bằng lệnh trên áp dụng khi dùng profile Development.

Khi áp dụng cập nhật dữ liệu trên database đã sử dụng, sao lưu trước và chọn đúng database đích. `Database/Kho.sql` tạo bảng giao dịch kho tham chiếu đến cây. Hai script [rà soát ảnh cũ](Database/CapNhatAnhDaRasoat.sql) và [bổ sung ảnh](Database/BoSungAnhCayConThieu.sql) áp dụng cho các hồ sơ khớp với đợt rà soát. Nguồn và giấy phép ảnh được ghi trong [danh mục ảnh](Database/DuocLieu_NguonAnh.csv), [ảnh cây thân gỗ](Database/DuocLieu_ThanGo_NguonAnh.csv) và [ảnh bổ sung](Database/DuocLieu_AnhBoSung_Nguon.csv).

## 3. Tạo tài khoản demo và chạy web

Cặp tài khoản dưới đây dùng cho bản chạy thử ở localhost. Các mật khẩu trong bảng được tạo khi chạy đoạn lệnh bên dưới với kho Identity mới.

| Vai trò | Email đăng nhập | Mật khẩu demo |
| --- | --- | --- |
| User | `user@duoclieu.local` | `DuocMocUser@2026` |
| Admin | `admin@duoclieu.local` | `DuocMocAdmin@2026` |

Chạy trong PowerShell tại thư mục dự án:

```powershell
dotnet restore .\DuocLieuMVC.csproj

$env:SeedDemoAccounts = 'true'
$env:DemoAccounts__UserPassword = 'DuocMocUser@2026'
$env:DemoAccounts__AdminPassword = 'DuocMocAdmin@2026'

dotnet run --project .\DuocLieuMVC.csproj --launch-profile DuocLieuMVC
```

Đợi dòng `Now listening on: http://localhost:5070` rồi mở trình duyệt. Giữ terminal mở khi sử dụng web. Nhấn **Ctrl+C** để dừng.

Lần sau, nếu tài khoản đã được tạo, chỉ cần chạy:

```powershell
dotnet run --project .\DuocLieuMVC.csproj --launch-profile DuocLieuMVC
```

Trong Visual Studio, mở `DuocLieuMVC.sln`, chọn profile **DuocLieuMVC**, rồi nhấn **Ctrl+F5**. Có thể tạo tài khoản một lần bằng PowerShell trước khi chạy từ Visual Studio.

Nếu SQLite đã có hai email demo, ứng dụng giữ mật khẩu hiện tại của chúng. Để thử đúng cặp email và mật khẩu trong bảng với kho tài khoản riêng, thêm biến sau vào cùng cửa sổ PowerShell trước khi chạy đoạn tạo demo:

```powershell
$env:ConnectionStrings__Sqlite = 'Data Source=duoclieu-demo.db'
```

Khi muốn quay lại kho mặc định, dừng web, chạy `Remove-Item Env:ConnectionStrings__Sqlite` trong cửa sổ đã đặt biến rồi chạy web lại. Chỉ dùng mật khẩu demo khi thử trên máy cục bộ.

## 4. Địa chỉ localhost và cách sử dụng

| Trang | Địa chỉ |
| --- | --- |
| Trang chủ | [http://localhost:5070/](http://localhost:5070/) |
| Đăng nhập | [http://localhost:5070/Account/Login](http://localhost:5070/Account/Login) |
| Đăng ký | [http://localhost:5070/Account/Register](http://localhost:5070/Account/Register) |
| Danh mục cây | [http://localhost:5070/CayDuocLieu](http://localhost:5070/CayDuocLieu) |
| Tra cứu theo bệnh | [http://localhost:5070/TraCuu/Benh](http://localhost:5070/TraCuu/Benh) |
| Yêu thích | [http://localhost:5070/YeuThich](http://localhost:5070/YeuThich) |
| Quản trị | [http://localhost:5070/Admin](http://localhost:5070/Admin) |
| Quản lý cây | [http://localhost:5070/Admin/DatabasePlants](http://localhost:5070/Admin/DatabasePlants) |
| Kho dược liệu | [http://localhost:5070/Admin/Inventory](http://localhost:5070/Admin/Inventory) |

- **User** có thể tìm theo tên cây hoặc tên khoa học, lọc theo nhóm, xem chi tiết và tra cứu bệnh, công dụng, bài thuốc, vùng trồng. Khi khách bấm trái tim, web đưa đến trang đăng nhập. Sau khi quay lại, bấm trái tim để lưu cây. Danh sách yêu thích được lưu theo phiên.
- **Admin** có thể quản lý cây, ảnh, nhóm cây và các danh mục tra cứu trong khu vực quản trị. Vào mục **Kho dược liệu** để nhập, xuất và xem tồn theo kg. Tài khoản User chỉ truy cập khu vực người dùng.

## 5. Xử lý lỗi thường gặp

- **Không vào được web**. Kiểm tra terminal đang chạy và mở đúng địa chỉ ở dòng `Now listening on`. Nếu cổng 5070 đang bận, dừng phiên web cũ bằng **Ctrl+C** tại terminal của phiên đó hoặc chạy trên cổng 5071 như bên dưới.
- **Không kết nối được SQL Server**. Kiểm tra dịch vụ, tên instance và tên database. Thử kết nối SSMS với cùng Windows Authentication trước khi chạy lại web.
- **Đăng nhập demo thất bại**. Chạy đủ các lệnh tạo demo trong cùng cửa sổ PowerShell. Nếu email đã tồn tại, dùng mật khẩu cũ, dùng kho SQLite demo riêng hoặc đặt lại qua **Quên mật khẩu**. Thư thử trong Development nằm ở `App_Data/mail` dưới dạng tệp `.eml`.
- **Một số ảnh chỉ hiện hình minh họa**. Giữ nguyên thư mục `wwwroot` khi chép dự án. Dữ liệu cài mới có một số ảnh mẫu. Khi chuyển danh mục đã hoàn thiện, cần chép cả ảnh tĩnh và ảnh tải lên cùng bản sao lưu SQL Server.

Ví dụ đổi cổng trong cùng cửa sổ PowerShell:

```powershell
$env:AccountEmail__PublicUrl = 'http://localhost:5071'
dotnet run --project .\DuocLieuMVC.csproj --launch-profile DuocLieuMVC -- --urls http://localhost:5071
```

Sau đó mở [http://localhost:5071/](http://localhost:5071/).
