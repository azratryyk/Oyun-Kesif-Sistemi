namespace NeOynasak.Models
{
    public class GameImage
    {
        public int ImageID { get; set; }

        public int GameID { get; set; }

        public string ImageURL { get; set; } = string.Empty;
        public Game Game { get; set; } = null!;
    }
}
