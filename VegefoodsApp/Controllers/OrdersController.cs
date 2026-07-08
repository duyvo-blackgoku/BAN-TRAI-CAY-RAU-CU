using Microsoft.AspNetCore.Mvc;
using VegefoodsApp.Auth;
using Microsoft.EntityFrameworkCore;
using VegefoodsApp.Data;
using VegefoodsApp.Models;

namespace VegefoodsApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly AppDbContext _db;
        public OrdersController(AppDbContext db) { _db = db; }

        public class OrderItemDto
        {
            public string Name { get; set; } = "";
            public decimal Price { get; set; }
            public int Quantity { get; set; }
        }
        public class OrderDto
        {
            public string Customer { get; set; } = "";
            public string? Phone { get; set; }
            public string? Email { get; set; }
            public string? Address { get; set; }
            public decimal Total { get; set; }
            public List<OrderItemDto> Items { get; set; } = new();
        }
        public class StatusDto { public string Status { get; set; } = ""; }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] OrderDto dto)
        {
            if (dto.Items == null || dto.Items.Count == 0)
                return BadRequest(new { message = "Giỏ hàng đang trống." });
            if (string.IsNullOrWhiteSpace(dto.Customer) || string.IsNullOrWhiteSpace(dto.Address))
                return BadRequest(new { message = "Vui lòng điền đầy đủ thông tin giao hàng." });

            var order = new Order
            {
                Customer = dto.Customer,
                Phone = dto.Phone,
                Email = dto.Email,
                Address = dto.Address,
                Total = dto.Total,
                Items = dto.Items.Select(i => new OrderItem { ProductName = i.Name, Price = i.Price, Quantity = i.Quantity }).ToList()
            };
            _db.Orders.Add(order);
            await _db.SaveChangesAsync();
            return Ok(new { id = order.Id });
        }

        [HttpGet]
        [AdminAuth]
        public async Task<IActionResult> GetAll() =>
            Ok(await _db.Orders.Include(o => o.Items).OrderByDescending(o => o.CreatedAt).ToListAsync());

        [HttpPut("{id}/status")]
        [AdminAuth]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] StatusDto dto)
        {
            var o = await _db.Orders.FindAsync(id);
            if (o == null) return NotFound();
            o.Status = dto.Status;
            await _db.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete]
        [AdminAuth]
        public async Task<IActionResult> DeleteAll()
        {
            _db.Orders.RemoveRange(_db.Orders);
            await _db.SaveChangesAsync();
            return Ok();
        }
    }
}
