# VegefoodsApp — Hướng dẫn chạy project

## 1. Cấu trúc project
```
VegefoodsApp/
├─ Controllers/        API controllers (đã có sẵn từ bạn)
├─ Models/              Entity classes (đã có sẵn từ bạn)
├─ Data/
│   ├─ AppDbContext.cs  DbContext + khai báo quan hệ giữa các bảng
│   └─ DbSeeder.cs      Hàm Hash mật khẩu + tạo tài khoản admin mặc định
├─ Auth/
│   ├─ AdminTokenStore.cs     Lưu token đăng nhập admin trong bộ nhớ
│   └─ AdminAuthAttribute.cs  Attribute [AdminAuth] chặn API cần quyền admin
├─ wwwroot/
│   ├─ index.html       Frontend (file bạn gửi)
│   ├─ css/, js/, images/, fonts/   ← CẦN BẠN COPY VÀO (xem mục 3)
├─ Program.cs
├─ appsettings.json
└─ VegefoodsApp.csproj
```

## 2. Việc cần làm trước khi chạy

### a) Sửa connection string
Mở `appsettings.json`, thay các giá trị mẫu bằng thông tin database Somee thật của bạn
(lấy trong trang quản lý MSSQL Database trên Somee, mục "Connection Strings" → chọn kiểu `SqlClient`):

```json
"DefaultConnection": "Data Source=xxx.somee.com;Initial Catalog=ten_db;User Id=ten_user;Password=mat_khau;TrustServerCertificate=True;Encrypt=False;MultipleActiveResultSets=True"
```

### b) Copy thư viện giao diện vào wwwroot
`index.html` có tham chiếu tới các file như `css/style.css`, `js/main.js`, `js/jquery.min.js`, owl-carousel, aos.js, bootstrap-datepicker... — đây là thư viện của template gốc, **không nằm trong code bạn gửi cho mình** nên mình chưa có để copy lại.
→ Bạn lấy các thư mục `css/`, `js/`, `images/`, `fonts/` từ project HTML gốc (trước khi "làm lộn") bỏ vào đúng `wwwroot/css/`, `wwwroot/js/`... thì trang mới lên giao diện đầy đủ.

### c) Tài khoản admin mặc định
Khi chạy lần đầu, hệ thống tự tạo:
- Username: `admin`
- Password: `admin123`

→ Đăng nhập xong nhớ đổi mật khẩu qua API `change-password` (form đổi mật khẩu trong trang admin nếu index.html đã có).

## 3. Chạy thử local
```bash
dotnet restore
dotnet run
```
Mở trình duyệt vào `https://localhost:xxxx` — `Program.cs` đã cấu hình để tự phục vụ `wwwroot/index.html`.

## 4. Về việc tạo bảng trong database
`DbSeeder.Seed()` dùng `Database.EnsureCreated()` — tự tạo toàn bộ bảng theo Model nếu database đang **trống**.
- Ưu điểm: không cần chạy lệnh Migration, hợp với hosting free như Somee.
- Nhược điểm: sau này nếu bạn **sửa Model** (thêm/bớt cột) thì `EnsureCreated()` sẽ **không** tự cập nhật bảng đã có sẵn. Lúc đó cần dùng Migrations:
  ```bash
  dotnet ef migrations add TenMigration
  dotnet ef database update
  ```
  (và đổi `DbSeeder.Seed()` từ `EnsureCreated()` sang `db.Database.Migrate()`).

## 5. Deploy lên Somee
- Publish project ở chế độ Release (`dotnet publish -c Release`), upload thư mục publish lên Somee qua FTP.
- Đảm bảo connection string trong `appsettings.json` trỏ đúng tới database Somee (không phải localhost).
