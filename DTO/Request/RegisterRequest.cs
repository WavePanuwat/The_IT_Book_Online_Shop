using System.ComponentModel.DataAnnotations;

namespace The_IT_Book_Online_Shop.DTO.Request
{
    public class RegisterRequest
    {
        [Required]
        public string Username { get; set; }
            = string.Empty;

        [Required]
        public string Password { get; set; }
            = string.Empty;

        [Required]
        public string Fullname { get; set; }
            = string.Empty;
    }
}