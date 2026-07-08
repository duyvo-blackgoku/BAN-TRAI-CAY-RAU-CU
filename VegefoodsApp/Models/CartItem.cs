using System.Text.Json.Serialization;

namespace VegefoodsApp.Models
{
    public class CartItem
    {
        public int Id { get; set; }

        public int MemberId { get; set; }
        [JsonIgnore]
        public Member? Member { get; set; }

        public int ProductId { get; set; }
        public Product? Product { get; set; }

        public int Quantity { get; set; }
    }
}
