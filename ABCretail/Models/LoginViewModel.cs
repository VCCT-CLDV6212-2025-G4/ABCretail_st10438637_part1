using System.ComponentModel.DataAnnotations;

namespace ABCretail.Models
{
    public class LoginViewModel
    {
        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        //Displays “Invalid login” message on the page
        public string? ErrorMessage { get; set; }
    }
}
