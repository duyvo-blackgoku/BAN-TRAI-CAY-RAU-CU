using System.Text.Json.Serialization;

namespace VegefoodsApp.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public decimal Price { get; set; }
        public decimal? OldPrice { get; set; }
        public string? Category { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public List<ProductImage> Images { get; set; } = new();
    }

    public class ProductImage
    {
        public int Id { get; set; }
        public int ProductId { get; set; }

        [JsonIgnore]
        public Product? Product { get; set; }

        // Lưu ảnh dạng base64 data URL (đơn giản, không cần thư mục upload riêng,
        // phù hợp với hosting free như Somee vì không cần quyền ghi file trên server).
        public string ImageData { get; set; } = "";
    }
}
