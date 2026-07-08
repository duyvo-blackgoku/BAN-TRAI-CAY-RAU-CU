using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VegefoodsApp.Auth;
using VegefoodsApp.Data;
using VegefoodsApp.Models;

namespace VegefoodsApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public ProductsController(AppDbContext db) { _db = db; }

        public class ProductDto
        {
            public int Id { get; set; }
            public string Name { get; set; } = "";
            public decimal Price { get; set; }
            public decimal? OldPrice { get; set; }
            public string? Category { get; set; }
            public string? Description { get; set; }
            public List<string> Images { get; set; } = new();
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await _db.Products.Include(p => p.Images).OrderByDescending(p => p.CreatedAt).ToListAsync();
            var result = products.Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                OldPrice = p.OldPrice,
                Category = p.Category,
                Description = p.Description,
                Images = p.Images.Select(i => i.ImageData).ToList()
            });
            return Ok(result);
        }

        [HttpPost]
        [AdminAuth]
        public async Task<IActionResult> Create([FromBody] ProductDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name) || dto.Price <= 0)
                return BadRequest(new { message = "Vui lòng nhập tên và giá sản phẩm hợp lệ." });

            var product = new Product
            {
                Name = dto.Name,
                Price = dto.Price,
                OldPrice = dto.OldPrice,
                Category = dto.Category,
                Description = dto.Description,
                Images = dto.Images.Select(img => new ProductImage { ImageData = img }).ToList()
            };
            _db.Products.Add(product);
            await _db.SaveChangesAsync();
            return Ok(new { id = product.Id });
        }

        [HttpPut("{id}")]
        [AdminAuth]
        public async Task<IActionResult> Update(int id, [FromBody] ProductDto dto)
        {
            var product = await _db.Products.Include(p => p.Images).FirstOrDefaultAsync(p => p.Id == id);
            if (product == null) return NotFound();

            product.Name = dto.Name;
            product.Price = dto.Price;
            product.OldPrice = dto.OldPrice;
            product.Category = dto.Category;
            product.Description = dto.Description;

            _db.ProductImages.RemoveRange(product.Images);
            product.Images = dto.Images.Select(img => new ProductImage { ImageData = img }).ToList();

            await _db.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete("{id}")]
        [AdminAuth]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _db.Products.FindAsync(id);
            if (product == null) return NotFound();
            _db.Products.Remove(product);
            await _db.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete]
        [AdminAuth]
        public async Task<IActionResult> DeleteAll()
        {
            _db.Products.RemoveRange(_db.Products);
            await _db.SaveChangesAsync();
            return Ok();
        }
    }
}
