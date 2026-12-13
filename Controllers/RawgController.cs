
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NeOynasak.Models;
using NeOynasak.Services;
using System.Text.Json;

namespace NeOynasak.Controllers
{
    public class RawgController : Controller
    {
        private readonly RawgService _rawgService;
        private readonly NeOynasakContext _context;

        public RawgController(
            RawgService rawgService,
            NeOynasakContext context)
        {
            _rawgService = rawgService;
            _context = context;
        }

        public async Task<IActionResult> Test()
        {
            try
            {
                using var games = await _rawgService.GetGamesAsync(10);

                return Content(
                    games.RootElement.GetProperty("results").ToString(),
                    "application/json");
            }
            catch (Exception ex)
            {
                return Content("RAWG API hatası: " + ex.Message);
            }
        }

        public async Task<IActionResult> Games()
        {
            try
            {
                using var games = await _rawgService.GetGamesAsync(20);

                var results = games.RootElement
                    .GetProperty("results")
                    .EnumerateArray()
                    .Select(game => game.Clone())
                    .ToList();

                return View(results);
            }
            catch (Exception ex)
            {
                return Content("RAWG API hatası: " + ex.Message);
            }
        }

        public async Task<IActionResult> Import(int pageSize = 20)
        {
            try
            {
                pageSize = Math.Clamp(pageSize, 1, 40);

                using var response =
                    await _rawgService.GetGamesAsync(pageSize);

                var results = response.RootElement
                    .GetProperty("results")
                    .EnumerateArray();

                var existingRawgIds = await _context.Games
                    .Where(g => g.RawgId.HasValue)
                    .Select(g => g.RawgId!.Value)
                    .ToListAsync();

                var genres = await _context.Genres.ToListAsync();
                var platforms = await _context.Platforms.ToListAsync();

                int addedCount = 0;
                int skippedCount = 0;

                foreach (var item in results)
                {
                    int rawgId = item.GetProperty("id").GetInt32();

                    if (existingRawgIds.Contains(rawgId))
                    {
                        skippedCount++;
                        continue;
                    }

                    string gameName =
                        item.GetProperty("name").GetString() ?? "İsimsiz Oyun";

                    string? imageUrl = null;

                    if (item.TryGetProperty("background_image", out var image) &&
                        image.ValueKind == JsonValueKind.String)
                    {
                        imageUrl = image.GetString();
                    }

                    DateTime? releaseDate = null;

                    if (item.TryGetProperty("released", out var released) &&
                        released.ValueKind == JsonValueKind.String &&
                        DateTime.TryParse(released.GetString(), out var parsedDate))
                    {
                        releaseDate = parsedDate;
                    }

                    var game = new Game
                    {
                        RawgId = rawgId,
                        GameName = gameName,
                        ReleaseDate = releaseDate,
                        ImageURL = imageUrl
                    };

                    _context.Games.Add(game);
                    await _context.SaveChangesAsync();

                    if (!string.IsNullOrWhiteSpace(imageUrl))
                    {
                        _context.GameImages.Add(new GameImage
                        {
                            GameID = game.GameID,
                            ImageURL = imageUrl
                        });
                    }

                    if (item.TryGetProperty("genres", out var gameGenres) &&
                        gameGenres.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var genreItem in gameGenres.EnumerateArray())
                        {
                            string? genreName =
                                genreItem.TryGetProperty("name", out var name)
                                    ? name.GetString()
                                    : null;

                            if (string.IsNullOrWhiteSpace(genreName))
                                continue;

                            var genre = genres.FirstOrDefault(g =>
                                g.GenreName.Equals(
                                    genreName,
                                    StringComparison.OrdinalIgnoreCase));

                            if (genre == null)
                            {
                                genre = new Genre
                                {
                                    GenreName = genreName
                                };

                                _context.Genres.Add(genre);
                                await _context.SaveChangesAsync();
                                genres.Add(genre);
                            }

                            _context.GameGenres.Add(new GameGenre
                            {
                                GameID = game.GameID,
                                GenreID = genre.GenreID
                            });
                        }
                    }

                    if (item.TryGetProperty("platforms", out var gamePlatforms) &&
                        gamePlatforms.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var platformItem in gamePlatforms.EnumerateArray())
                        {
                            if (!platformItem.TryGetProperty("platform", out var platformData))
                                continue;

                            string? platformName =
                                platformData.TryGetProperty("name", out var name)
                                    ? name.GetString()
                                    : null;

                            if (string.IsNullOrWhiteSpace(platformName))
                                continue;

                            var platform = platforms.FirstOrDefault(p =>
                                p.PlatformName.Equals(
                                    platformName,
                                    StringComparison.OrdinalIgnoreCase));

                            if (platform == null)
                            {
                                platform = new Platform
                                {
                                    PlatformName = platformName
                                };

                                _context.Platforms.Add(platform);
                                await _context.SaveChangesAsync();
                                platforms.Add(platform);
                            }

                            _context.GamePlatforms.Add(new GamePlatform
                            {
                                GameID = game.GameID,
                                PlatformID = platform.PlatformID
                            });
                        }
                    }

                    existingRawgIds.Add(rawgId);
                    addedCount++;
                }

                await _context.SaveChangesAsync();

                return Content(
                    $"Aktarım tamamlandı!\n" +
                    $"Eklenen oyun: {addedCount}\n" +
                    $"Zaten mevcut olan: {skippedCount}");
            }
            catch (Exception ex)
            {
                return Content("Aktarım hatası: " + ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> UpdateDetails()
        {
            try
            {
                var games = await _context.Games
                    .Where(g => g.RawgId.HasValue)
                    .ToListAsync();

                int updatedCount = 0;

                foreach (var game in games)
                {
                    using var details =
                        await _rawgService.GetGameDetailsAsync(game.RawgId!.Value);

                    var data = details.RootElement;

                    if (data.TryGetProperty("description_raw", out var description) &&
                        description.ValueKind == JsonValueKind.String)
                    {
                        game.Description = description.GetString();
                    }

                    if (data.TryGetProperty("developers", out var developers) &&
                        developers.ValueKind == JsonValueKind.Array)
                    {
                        game.Developer = string.Join(", ",
                            developers.EnumerateArray()
                                .Select(d => d.TryGetProperty("name", out var name)
                                    ? name.GetString()
                                    : null)
                                .Where(name => !string.IsNullOrWhiteSpace(name)));
                    }

                    if (data.TryGetProperty("publishers", out var publishers) &&
                        publishers.ValueKind == JsonValueKind.Array)
                    {
                        game.Publisher = string.Join(", ",
                            publishers.EnumerateArray()
                                .Select(p => p.TryGetProperty("name", out var name)
                                    ? name.GetString()
                                    : null)
                                .Where(name => !string.IsNullOrWhiteSpace(name)));
                    }

                    if (data.TryGetProperty("rating", out var rating) &&
                        rating.ValueKind == JsonValueKind.Number)
                    {
                        game.Rating = rating.GetDecimal();
                    }

                    updatedCount++;

                    await _context.SaveChangesAsync();

                    await Task.Delay(300);
                }

                return Content(
                    $"Detay güncelleme tamamlandı!\n" +
                    $"İşlenen oyun sayısı: {updatedCount}");
            }
            catch (Exception ex)
            {
                return Content(
                    "Detay güncelleme hatası: " +
                    ex.GetBaseException().Message);
            }
        }
    }
}
