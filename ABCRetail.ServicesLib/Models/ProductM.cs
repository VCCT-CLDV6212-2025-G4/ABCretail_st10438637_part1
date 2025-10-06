using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Azure;
using Azure.Data.Tables;

namespace ABCretail.Models
{
    public class ProductM : ITableEntity
    {
        public string PartitionKey { get; set; } = "PRODUCT";
        public string RowKey { get; set; } = Guid.NewGuid().ToString();

        [Key]
        public string? ProductId { get; set; }

        [Required]
        public string Name { get; set; }


        [Range(0, 1_000_000)]
        public double Price { get; set; }


        public string? Description { get; set; }


        public string? ImageUrl { get; set; }
        public DateTimeOffset? Timestamp { get; set; }   
        public ETag ETag { get; set; }
    }
}
