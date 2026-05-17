using Microsoft.AspNetCore.Mvc;
using The_IT_book_online_shop.Services;

namespace The_IT_book_online_shop.Controllers
{
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly BookService _bookService;

        public BookController(BookService bookService)
        {
            _bookService = bookService;
        }

        [HttpGet("books")]
        public async Task<IActionResult> GetBooks()
        {
            try
            {
                var books =
                    await _bookService.GetBooks();

                return Ok(books);
            }
            catch (Exception ex)
            {
                return StatusCode(
                    500,
                    ex.Message);
            }
        }
    }
}