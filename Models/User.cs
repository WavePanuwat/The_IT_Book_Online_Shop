namespace The_IT_book_online_shop.Models
{
    public class User
    {
        public int Id { get; set; }

        public string Username { get; set; }
            = string.Empty;

        public string Password { get; set; }
            = string.Empty;

        public string Fullname { get; set; }
            = string.Empty;

        public DateTime CreatedAt { get; set; }
            = DateTime.UtcNow;

        public List<LikeBook> LikeBooks { get; set; }
            = new();
    }
}