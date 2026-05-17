using System.Net.Http.Json;
using The_IT_Book_Online_Shop.DTO.Response;

namespace The_IT_book_online_shop.Services
{
    public class BookService
    {
        private readonly HttpClient _httpClient;

        public BookService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<object> GetBooks()
        {

            // ทดสอบ Mock data uncomment บรรทัดที่ 19 
             //return new { success = true, data = GetMockBooks() };

            try
            {
                var response =
                    await _httpClient
                        .GetFromJsonAsync<BookStoreResponse>(
                            "https://api.itbook.store/1.0/search/mysql");

                if (response != null && response.Books.Any())
                {
                    return new
                    {
                        success = true,
                        data = response.Books
                            .OrderBy(x => x.Title)
                            .ToList()
                    };
                }

                return new
                {
                    success = false,
                    message = "No books found"
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"External API failed: {ex.Message}");

                return new
                {
                    success = false,
                    message = "External API unavailable",
                    error = ex.Message
                };
            }
        }

        // ใช้ test เมื่อ API ล้ม
        private List<BookDto> GetMockBooks()
        {
            return new List<BookDto>
            {
                new BookDto
                {
                    BookId = "8781492056065",
                    Title = "Learning MySQL",
                    Subtitle = "Get a Handle on Your Data",
                    Price = "$35.99",
                    Image = "",
                    Url = "https://itbook.store/books/8781492056065"
                },
                new BookDto
                {
                    BookId = "9781484236552",
                    Title = "ASP.NET Core Web API",
                    Subtitle = "Build REST APIs with .NET 8",
                    Price = "$42.99",
                    Image = "",
                    Url = "https://itbook.store/books/9781484236552"
                },
                new BookDto
                {
                    BookId = "7781430262855",
                    Title = "Entity Framework Core Guide",
                    Subtitle = "Learn EF Core",
                    Price = "$28.99",
                    Image = "",
                    Url = "https://itbook.store/books/7781430262855"
                }
            }
            .OrderBy(x => x.Title)
            .ToList();
        }
    }
}