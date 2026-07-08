using Microsoft.AspNetCore.Mvc;
using VegefoodsApp.Auth;
using Microsoft.EntityFrameworkCore;
using VegefoodsApp.Data;
using VegefoodsApp.Models;

namespace VegefoodsApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MembersController : ControllerBase
    {
        private readonly AppDbContext _db;
        public MembersController(AppDbContext db) { _db = db; }

        public class RegisterDto
        {
            public string FullName { get; set; } = "";
            public string Phone { get; set; } = "";
            public string Email { get; set; } = "";
            public string Password { get; set; } = "";
            public string Address { get; set; } = "";
        }
        public class LoginDto
        {
            public string Email { get; set; } = "";
            public string Password { get; set; } = "";
        }

        private static object ToPublicDto(Member m) => new
        {
            id = m.Id,
            fullName = m.FullName,
            phone = m.Phone,
            email = m.Email,
            address = m.Address,
            createdAt = m.CreatedAt
        };

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.FullName) || string.IsNullOrWhiteSpace(dto.Phone) ||
                string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Address))
                return BadRequest(new { message = "Vui lòng điền đầy đủ tất cả các trường." });

            if (dto.Password.Length < 6)
                return BadRequest(new { message = "Mật khẩu cần tối thiểu 6 ký tự." });

            if (await _db.Members.AnyAsync(m => m.Email == dto.Email))
                return BadRequest(new { message = "Email này đã được đăng ký." });

            var member = new Member
            {
                FullName = dto.FullName,
                Phone = dto.Phone,
                Email = dto.Email,
                PasswordHash = DbSeeder.Hash(dto.Password),
                Address = dto.Address
            };
            _db.Members.Add(member);
            await _db.SaveChangesAsync();
            return Ok(ToPublicDto(member));
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var hash = DbSeeder.Hash(dto.Password);
            var member = await _db.Members.FirstOrDefaultAsync(m => m.Email == dto.Email && m.PasswordHash == hash);
            if (member == null) return BadRequest(new { message = "Email hoặc mật khẩu không đúng." });
            return Ok(ToPublicDto(member));
        }

        [HttpGet]
        [AdminAuth]
        public async Task<IActionResult> GetAll()
        {
            var members = await _db.Members.OrderByDescending(m => m.CreatedAt).ToListAsync();
            return Ok(members.Select(ToPublicDto));
        }

        [HttpDelete("{id}")]
        [AdminAuth]
        public async Task<IActionResult> Delete(int id)
        {
            var m = await _db.Members.FindAsync(id);
            if (m == null) return NotFound();
            _db.Members.Remove(m);
            await _db.SaveChangesAsync();
            return Ok();
        }
    }
}
