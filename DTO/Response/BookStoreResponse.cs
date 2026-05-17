using System.Text.Json.Serialization;

namespace The_IT_Book_Online_Shop.DTO.Response
{
    public class BookStoreResponse
    {
        [JsonPropertyName("books")]
        public List<BookDto> Books { get; set; } = new();
    }

    public class BookDto
    {
        public string BookId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Subtitle { get; set; } = string.Empty;
        public string Price { get; set; } = string.Empty;
        public string Image { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
    }
}