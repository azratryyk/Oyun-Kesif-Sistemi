
namespace NeOynasak.Models
{
    public class UserGameStatus
    {
        public int UserID { get; set; }

        public int GameID { get; set; }

        public string Status { get; set; } = string.Empty;

        public DateTime? UpdatedAt { get; set; }

        public User User { get; set; } = null!;

        public Game Game { get; set; } = null!;
    }
}
