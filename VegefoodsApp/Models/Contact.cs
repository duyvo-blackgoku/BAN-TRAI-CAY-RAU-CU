namespace VegefoodsApp.Models
{
    public class Contact
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Message { get; set; } = "";
        public string Status { get; set; } = "Chưa xử lý";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
