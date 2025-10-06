namespace ABCretail.Models
{
    public class OrderMessage
    {
        public string OrderId { get; set; } = default!;
        public string CustomerId { get; set; } = "";
        public decimal Total { get; set; }
        public string Status { get; set; } = "Submitted";
        public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
    }
}
