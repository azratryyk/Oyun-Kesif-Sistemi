
namespace NeOynasak.Models
{
    public class User
    {
        public int UserID { get; set; }

        public string Username { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public DateTime? CreatedAt { get; set; }

        public string? Bio { get; set; }

        public string? ProfileImagePath { get; set; }

        public ICollection<UserGameStatus> GameStatuses { get; set; }
            = new List<UserGameStatus>();
    }
}