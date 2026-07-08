using System.Security.Cryptography;
using System.Text;
using VegefoodsApp.Models;

namespace VegefoodsApp.Data
{
    public static class DbSeeder
    {
        // Hash mật khẩu một chiều bằng SHA-256 (đơn giản, đủ dùng cho đồ án/website nhỏ).
        // Lưu ý: không dùng cách này cho hệ thống thật cần bảo mật cao, nên dùng ASP.NET Core Identity + BCrypt/PBKDF2.
        public static string Hash(string input)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input ?? ""));
            var sb = new StringBuilder();
            foreach (var b in bytes) sb.Append(b.ToString("x2"));
            return sb.ToString();
        }

        // Tạo database (nếu chưa có) và seed tài khoản admin mặc định khi chạy lần đầu.
        public static void Seed(AppDbContext db)
        {
            // EnsureCreated: tạo database + bảng theo Model hiện tại nếu database CHƯA tồn tại.
            // Phù hợp khi bạn không muốn dùng Migrations trên hosting free như Somee.
            // Nếu sau này bạn sửa Model (thêm cột...), hãy dùng Migrations (dotnet ef) thay vì EnsureCreated.
            db.Database.EnsureCreated();

            if (!db.AdminUsers.Any())
            {
                db.AdminUsers.Add(new AdminUser
                {
                    Username = "admin",
                    PasswordHash = Hash("admin123")
                });
                db.SaveChanges();
            }
        }
    }
}
