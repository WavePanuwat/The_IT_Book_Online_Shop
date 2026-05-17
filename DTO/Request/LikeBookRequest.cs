using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace The_IT_Book_Online_Shop.DTO.Request
{
    public class LikeBookRequest
    {
        [Required]
        [JsonPropertyName("user_id")]
        public int UserId { get; set; }

        [Required]
        [MaxLength(13)]
        [JsonPropertyName("book_id")]
        public string BookId { get; set; }
            = string.Empty;
    }
}