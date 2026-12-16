
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NeOynasak.Models;
using System.Security.Claims;

namespace NeOynasak.Controllers
{
    public class RecommendationsController : Controller
    {
        private readonly NeOynasakContext _context;

        public RecommendationsController(NeOynasakContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userIdValue == null)
                return RedirectToAction("Login", "Account");

            int userId = int.Parse(userIdValue);

            // Kullanıcının favori oyunlarını al
            var favoriteGameIds = await _context.Favorites
                .Where(f => f.UserID == userId)
                .Select(f => f.GameID)
                .ToListAsync();

            // Favori oyunların türlerini bul
            var favoriteGenreIds = await _context.GameGenres
                .Where(gg => favoriteGameIds.Contains(gg.GameID))
                .Select(gg => gg.GenreID)
                .Distinct()
                .ToListAsync();

            // Kullanıcının ilgi duyduğu türlerin isimlerini al
            ViewBag.PreferredGenres = await _context.Genres
                .Where(g => favoriteGenreIds.Contains(g.GenreID))
                .Select(g => g.GenreName)
                .ToListAsync();

            List<Game> recommendations;

            if (favoriteGenreIds.Any())
            {
                // Favori türlerle eşleşen oyunları öner
                recommendations = await _context.Games
                    .Include(g => g.GameImages)
                    .Where(g =>
                        !favoriteGameIds.Contains(g.GameID) &&
                        _context.GameGenres.Any(gg =>
                            gg.GameID == g.GameID &&
                            favoriteGenreIds.Contains(gg.GenreID)))
                    .OrderByDescending(g => _context.GameGenres.Count(gg =>
                        gg.GameID == g.GameID &&
                        favoriteGenreIds.Contains(gg.GenreID)))
                    .ThenByDescending(g => g.Rating)
                    .Take(12)
                    .ToListAsync();

                ViewBag.IsFallback = false;
            }
            else
            {
                // Favorisi olmayan kullanıcıya en yüksek puanlı oyunları göster
                recommendations = await _context.Games
                    .Include(g => g.GameImages)
                    .Where(g => g.Rating != null)
                    .OrderByDescending(g => g.Rating)
                    .Take(12)
                    .ToListAsync();

                ViewBag.IsFallback = true;
            }

            // Her oyunun neden önerildiğini belirle
            var recommendationReasons = new Dictionary<int, string>();

            if (favoriteGenreIds.Any())
            {
                var recommendationIds = recommendations
                    .Select(g => g.GameID)
                    .ToList();

                var matchedGenres = await _context.GameGenres
                    .Where(gg =>
                        recommendationIds.Contains(gg.GameID) &&
                        favoriteGenreIds.Contains(gg.GenreID))
                    .Join(
                        _context.Genres,
                        gg => gg.GenreID,
                        genre => genre.GenreID,
                        (gg, genre) => new
                        {
                            gg.GameID,
                            genre.GenreName
                        })
                    .ToListAsync();

                recommendationReasons = matchedGenres
                    .GroupBy(g => g.GameID)
                    .ToDictionary(
                        group => group.Key,
                        group => string.Join(", ",
                            group.Select(g => g.GenreName).Distinct())
                    );
            }
            else
            {
                foreach (var game in recommendations)
                {
                    recommendationReasons[game.GameID] =
                        "Yüksek RAWG puanı nedeniyle önerildi.";
                }
            }

            ViewBag.RecommendationReasons = recommendationReasons;

            return View(recommendations);
        }
    }
}
