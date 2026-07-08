using Microsoft.AspNetCore.Mvc;
using VegefoodsApp.Auth;
using Microsoft.EntityFrameworkCore;
using VegefoodsApp.Data;
using VegefoodsApp.Models;

namespace VegefoodsApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContactsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public ContactsController(AppDbContext db) { _db = db; }

        public class ContactDto
        {
            public string FullName { get; set; } = "";
            public string Email { get; set; } = "";
            public string Message { get; set; } = "";
        }
        public class StatusDto { public string Status { get; set; } = ""; }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ContactDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.FullName) || string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Message))
                return BadRequest(new { message = "Vui lòng điền đầy đủ họ tên, email và nội dung." });

            _db.Contacts.Add(new Contact { FullName = dto.FullName, Email = dto.Email, Message = dto.Message });
            await _db.SaveChangesAsync();
            return Ok();
        }

        [HttpGet]
        [AdminAuth]
        public async Task<IActionResult> GetAll() =>
            Ok(await _db.Contacts.OrderByDescending(c => c.CreatedAt).ToListAsync());

        [HttpPut("{id}/status")]
        [AdminAuth]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] StatusDto dto)
        {
            var c = await _db.Contacts.FindAsync(id);
            if (c == null) return NotFound();
            c.Status = dto.Status;
            await _db.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete("{id}")]
        [AdminAuth]
        public async Task<IActionResult> Delete(int id)
        {
            var c = await _db.Contacts.FindAsync(id);
            if (c == null) return NotFound();
            _db.Contacts.Remove(c);
            await _db.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete]
        [AdminAuth]
        public async Task<IActionResult> DeleteAll()
        {
            _db.Contacts.RemoveRange(_db.Contacts);
            await _db.SaveChangesAsync();
            return Ok();
        }
    }
}
