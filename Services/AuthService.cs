using Microsoft.EntityFrameworkCore;
using The_IT_book_online_shop.Data;
using The_IT_book_online_shop.Models;
using The_IT_Book_Online_Shop.DTO.Request;

namespace The_IT_book_online_shop.Services
{
    public class AuthService
    {
        private readonly AppDbContext _context;

        public AuthService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<object> Register(
            RegisterRequest req)
        {
            bool usernameExists =
                await _context.Users
                    .AnyAsync(x =>
                        x.Username == req.Username);

            if (usernameExists)
            {
                throw new Exception(
                    "Username already exists");
            }

            string hashedPassword =
                BCrypt.Net.BCrypt
                    .HashPassword(req.Password);

            var user = new User
            {
                Username = req.Username,
                Password = hashedPassword,
                Fullname = req.Fullname
            };

            _context.Users.Add(user);

            await _context.SaveChangesAsync();

            return new
            {
                user.Id,
                user.Username,
                user.Fullname
            };
        }

        public async Task<object> Login(
            LoginRequest req)
        {
            var user =
                await _context.Users
                    .FirstOrDefaultAsync(x =>
                        x.Username == req.Username);

            if (user == null)
            {
                throw new Exception(
                    "Invalid username or password");
            }

            bool validPassword =
                BCrypt.Net.BCrypt.Verify(
                    req.Password,
                    user.Password);

            if (!validPassword)
            {
                throw new Exception(
                    "Invalid username or password");
            }

            return new
            {
                user.Id,
                user.Username,
                user.Fullname
            };
        }
    }
}