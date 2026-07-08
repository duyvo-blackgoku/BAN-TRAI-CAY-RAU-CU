using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VegefoodsApp.Data;
using VegefoodsApp.Models;

namespace VegefoodsApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CartController : ControllerBase
    {
        private readonly AppDbContext _db;
        public CartController(AppDbContext db) { _db = db; }

        public class CartItemDto
        {
            public int Id { get; set; }
            public int ProductId { get; set; }
            public int Quantity { get; set; }
        }
        public class AddDto
        {
            public int MemberId { get; set; }
            public int ProductId { get; set; }
            public int Quantity { get; set; } = 1;
        }
        public class QtyDto
        {
            public int Quantity { get; set; }
        }

        // Lấy giỏ hàng hiện tại của 1 thành viên (gọi sau khi đăng nhập/đăng ký)
        [HttpGet("{memberId}")]
        public async Task<IActionResult> GetByMember(int memberId)
        {
            var items = await _db.CartItems
                .Where(c => c.MemberId == memberId)
                .Select(c => new CartItemDto { Id = c.Id, ProductId = c.ProductId, Quantity = c.Quantity })
                .ToListAsync();
            return Ok(items);
        }

        // Thêm sản phẩm vào giỏ (nếu đã có thì cộng dồn số lượng)
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] AddDto dto)
        {
            var existing = await _db.CartItems.FirstOrDefaultAsync(c => c.MemberId == dto.MemberId && c.ProductId == dto.ProductId);
            if (existing != null)
            {
                existing.Quantity += dto.Quantity;
            }
            else
            {
                _db.CartItems.Add(new CartItem { MemberId = dto.MemberId, ProductId = dto.ProductId, Quantity = dto.Quantity });
            }
            await _db.SaveChangesAsync();
            return Ok();
        }

        // Cập nhật số lượng 1 dòng giỏ hàng
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateQuantity(int id, [FromBody] QtyDto dto)
        {
            var item = await _db.CartItems.FindAsync(id);
            if (item == null) return NotFound();
            if (dto.Quantity <= 0)
            {
                _db.CartItems.Remove(item);
            }
            else
            {
                item.Quantity = dto.Quantity;
            }
            await _db.SaveChangesAsync();
            return Ok();
        }

        // Xóa 1 dòng giỏ hàng
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _db.CartItems.FindAsync(id);
            if (item == null) return NotFound();
            _db.CartItems.Remove(item);
            await _db.SaveChangesAsync();
            return Ok();
        }

        // Xóa toàn bộ giỏ hàng của 1 thành viên (gọi sau khi đặt hàng thành công)
        [HttpDelete("member/{memberId}")]
        public async Task<IActionResult> ClearForMember(int memberId)
        {
            var items = _db.CartItems.Where(c => c.MemberId == memberId);
            _db.CartItems.RemoveRange(items);
            await _db.SaveChangesAsync();
            return Ok();
        }
    }
}
