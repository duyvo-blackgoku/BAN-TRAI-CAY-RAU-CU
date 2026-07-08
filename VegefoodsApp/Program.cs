using Microsoft.EntityFrameworkCore;
using VegefoodsApp.Auth;
using VegefoodsApp.Data;

var builder = WebApplication.CreateBuilder(args);

// ── Đăng ký dịch vụ ──
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Kết nối SQL Server (connection string lấy từ appsettings.json, mục "DefaultConnection")
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Lưu token đăng nhập admin dùng chung toàn ứng dụng
builder.Services.AddSingleton<AdminTokenStore>();

// Cho phép gọi API từ mọi nguồn (đơn giản hóa cho đồ án; siết lại nếu triển khai thật)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

var app = builder.Build();

// ── Tạo database + seed tài khoản admin mặc định (admin / admin123) khi chạy lần đầu ──
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    DbSeeder.Seed(db);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseDefaultFiles();   // tự động phục vụ wwwroot/index.html khi vào "/"
app.UseStaticFiles();    // phục vụ css/js/images trong wwwroot

app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

app.MapFallbackToFile("index.html"); // các route không khớp API thì trả về index.html (SPA)

app.Run();
