using System.ComponentModel.DataAnnotations;

namespace The_IT_Book_Online_Shop.DTO.Request
{
    public class LoginRequest
    {
        [Required]
        public string Username { get; set; }
            = string.Empty;

        [Required]
        public string Password { get; set; }
            = string.Empty;
    }
}