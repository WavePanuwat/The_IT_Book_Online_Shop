using Microsoft.AspNetCore.Mvc;
using The_IT_book_online_shop.Services;
using The_IT_Book_Online_Shop.DTO.Request;

namespace The_IT_book_online_shop.Controllers
{
    [ApiController]
    [Route("user")]
    public class UserController : ControllerBase
    {
        private readonly UserService _userService;

        public UserController(
            UserService userService)
        {
            _userService = userService;
        }

        [HttpPost("like")]
        public async Task<IActionResult> Like(
            LikeBookRequest req)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var result =
                    await _userService
                        .LikeBook(req);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}