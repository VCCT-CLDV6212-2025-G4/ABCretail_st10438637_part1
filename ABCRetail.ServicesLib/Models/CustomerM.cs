using Azure;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Azure.Data.Tables;

namespace ABCretail.Models
{
    public class CustomerM : ITableEntity
    {
        public string PartitionKey { get; set; } = "CUSTOMER";
        public string RowKey { get; set; } = Guid.NewGuid().ToString(); 

        [Key]
        public string? CustomerId { get; set; }

        [Required]
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }


        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }
    }
}
