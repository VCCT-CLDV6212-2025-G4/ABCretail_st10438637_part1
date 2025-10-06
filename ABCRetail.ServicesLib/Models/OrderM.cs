using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Azure.Data.Tables;
using Azure;

namespace ABCretail.Models
{
    public class OrderM : ITableEntity
    {
        public string PartitionKey { get; set; } = "ORDER";
        public string RowKey { get; set; } = Guid.NewGuid().ToString();

        [Key]
        public string? OrderId { get; set; }
        
        public int Quantity { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; } = "Submitted";

        [ForeignKey("Customer")]

        // Foreign key link to Customer
        public string CustomerId { get; set; }


        // Foreign key link to Product
        [ForeignKey("Product")]
        public string ProductId { get; set; }


        public DateTimeOffset? Timestamp { get; set; }   
        public ETag ETag { get; set; }
    }
}
