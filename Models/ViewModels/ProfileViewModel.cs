using NeOynasak.Models;

namespace NeOynasak.Models.ViewModels
{
    public class ProfileViewModel
    {
        public User User { get; set; } = null!;

        public List<UserGameStatus> GameStatuses { get; set; }
            = new List<UserGameStatus>();

        public List<Review> Reviews { get; set; }
            = new List<Review>();

        public bool IsOwner { get; set; }

        public int CompletedCount =>
            GameStatuses.Count(s => s.Status == "Tamamlandı");

        public int PlayingCount =>
            GameStatuses.Count(s => s.Status == "Oynanıyor");

        public int WantToPlayCount =>
            GameStatuses.Count(s => s.Status == "Oynanacak");
    }
}