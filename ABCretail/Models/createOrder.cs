using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ABCretail.Models
{
    public class createOrder
    {
        [Required(ErrorMessage = "Pick a customer")]
        public string? SelectedCustomerId { get; set; }

        [Required(ErrorMessage = "Pick a product")]
        public string? SelectedProductId { get; set; }

        [Range(1, 99999, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; } = 1;

        public List<SelectListItem> Customers { get; set; } = new();
        public List<SelectListItem> Products { get; set; } = new();
    }
}
