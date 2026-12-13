
namespace NeOynasak.Models
{
    public class Favorite
    {
        public int UserID { get; set; }

        public int GameID { get; set; }

        public DateTime? AddedAt { get; set; }

        public User User { get; set; } = null!;

        public Game Game { get; set; } = null!;
    }
}
