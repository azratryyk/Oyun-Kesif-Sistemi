
namespace NeOynasak.Models
{
    public class Game
    {
        public int GameID { get; set; }

        public int? RawgId { get; set; }

        public string GameName { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime? ReleaseDate { get; set; }

        public string? Developer { get; set; }

        public string? Publisher { get; set; }

        public string? ImageURL { get; set; }

        public decimal? Rating { get; set; }

        public ICollection<GameImage> GameImages { get; set; } = new List<GameImage>();
    }
}
