using Microsoft.EntityFrameworkCore;
using The_IT_book_online_shop.Data;
using The_IT_book_online_shop.Models;
using The_IT_Book_Online_Shop.DTO.Request;

namespace The_IT_book_online_shop.Services
{
    public class UserService
    {
        private readonly AppDbContext _context;

        public UserService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<object> LikeBook(
            LikeBookRequest req)
        {
            var user =
                await _context.Users
                    .FindAsync(req.UserId);

            if (user == null)
            {
                throw new Exception(
                    "User not found");
            }

            bool alreadyLiked =
                await _context.LikeBooks
                    .AnyAsync(x =>
                        x.UserId == req.UserId &&
                        x.BookId == req.BookId);

            if (alreadyLiked)
            {
                throw new Exception(
                    "Book already liked");
            }

            var like = new LikeBook
            {
                UserId = req.UserId,
                BookId = req.BookId
            };

            _context.LikeBooks.Add(like);

            await _context.SaveChangesAsync();

            return new
            {
                like.Id,
                like.BookId
            };
        }
    }
}