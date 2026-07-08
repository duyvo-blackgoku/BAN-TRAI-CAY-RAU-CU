using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VegefoodsApp.Auth;
using VegefoodsApp.Data;

namespace VegefoodsApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly AdminTokenStore _tokenStore;
        public AdminController(AppDbContext db, AdminTokenStore tokenStore)
        {
            _db = db;
            _tokenStore = tokenStore;
        }

        public class LoginDto
        {
            public string Username { get; set; } = "";
            public string Password { get; set; } = "";
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var hash = DbSeeder.Hash(dto.Password ?? "");
            var ok = await _db.AdminUsers.AnyAsync(a => a.Username == dto.Username && a.PasswordHash == hash);
            if (!ok) return BadRequest(new { message = "Sai tài khoản hoặc mật khẩu." });

            var token = _tokenStore.CreateToken();
            return Ok(new { success = true, token = token });
        }

        [HttpPost("logout")]
        [AdminAuth]
        public IActionResult Logout()
        {
            var token = Request.Headers["X-Admin-Token"].FirstOrDefault();
            _tokenStore.Revoke(token);
            return Ok();
        }

        public class ChangePasswordDto
        {
            public string Username { get; set; } = "";
            public string OldPassword { get; set; } = "";
            public string NewPassword { get; set; } = "";
        }

        [HttpPost("change-password")]
        [AdminAuth]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
        {
            var oldHash = DbSeeder.Hash(dto.OldPassword ?? "");
            var admin = await _db.AdminUsers.FirstOrDefaultAsync(a => a.Username == dto.Username && a.PasswordHash == oldHash);
            if (admin == null) return BadRequest(new { message = "Mật khẩu cũ không đúng." });
            if ((dto.NewPassword ?? "").Length < 6) return BadRequest(new { message = "Mật khẩu mới cần tối thiểu 6 ký tự." });
            admin.PasswordHash = DbSeeder.Hash(dto.NewPassword);
            await _db.SaveChangesAsync();
            return Ok(new { success = true });
        }
    }
}
