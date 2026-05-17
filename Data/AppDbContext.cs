using Microsoft.EntityFrameworkCore;
using The_IT_book_online_shop.Models;

namespace The_IT_book_online_shop.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(
            DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<LikeBook> LikeBooks { get; set; }

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasIndex(x => x.Username)
                .IsUnique();

            modelBuilder.Entity<LikeBook>()
                .HasIndex(x => new
                {
                    x.UserId,
                    x.BookId
                })
                .IsUnique();

            modelBuilder.Entity<LikeBook>()
                .HasOne(x => x.User)
                .WithMany(x => x.LikeBooks)
                .HasForeignKey(x => x.UserId);
        }
    }
}