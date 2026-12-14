
namespace NeOynasak.Models
{
    public class Review
    {
        public int ReviewID { get; set; }

        public int UserID { get; set; }

        public int GameID { get; set; }

        public int Rating { get; set; }

        public string? Comment { get; set; }

        public DateTime? CreatedAt { get; set; }

        public User User { get; set; } = null!;

        public Game Game { get; set; } = null!;
    }
}
