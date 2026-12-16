
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using NeOynasak.Models;
using System.Security.Claims;

namespace NeOynasak.Controllers
{
    public class HomeController : Controller
    {
        private readonly NeOynasakContext _context;

        public HomeController(NeOynasakContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Games(int? genreId, int? platformId, string? search)
        {
            var games = _context.Games
                .Include(g => g.GameImages)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                games = games.Where(g =>
                    g.GameName.Contains(search));
            }

            if (genreId.HasValue)
            {
                games = games.Where(g => _context.GameGenres
                    .Any(gg => gg.GameID == g.GameID &&
                               gg.GenreID == genreId.Value));
            }

            if (platformId.HasValue)
            {
                games = games.Where(g => _context.GamePlatforms
                    .Any(gp => gp.GameID == g.GameID &&
                               gp.PlatformID == platformId.Value));
            }

            ViewBag.Search = search;

            ViewBag.Genres = new SelectList(
                await _context.Genres.ToListAsync(),
                "GenreID", "GenreName", genreId);

            ViewBag.Platforms = new SelectList(
                await _context.Platforms.ToListAsync(),
                "PlatformID", "PlatformName", platformId);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            ViewBag.FavoriteGameIds = new List<int>();

            if (userId != null)
            {
                ViewBag.FavoriteGameIds = await _context.Favorites
                    .Where(f => f.UserID == int.Parse(userId))
                    .Select(f => f.GameID)
                    .ToListAsync();
            }

            return View(await games.ToListAsync());
        }

        // Etiketlere göre oyun keşfetme
        public async Task<IActionResult> Explore(int? tagId)
        {
            var tags = await _context.Tags
                .OrderBy(t => t.TagName)
                .ToListAsync();

            var games = _context.Games
                .Include(g => g.GameImages)
                .Where(g => _context.GameTags
                    .Any(gt => gt.GameID == g.GameID))
                .AsQueryable();

            if (tagId.HasValue)
            {
                games = games.Where(g => _context.GameTags
                    .Any(gt => gt.GameID == g.GameID &&
                               gt.TagID == tagId.Value));

                ViewBag.SelectedTag = tags
                    .FirstOrDefault(t => t.TagID == tagId.Value)?.TagName;
            }
            else
            {
                ViewBag.SelectedTag = "Tüm Etiketler";
            }

            ViewBag.Tags = tags;
            ViewBag.SelectedTagId = tagId;

            return View(await games
                .OrderBy(g => g.GameName)
                .ToListAsync());
        }

        // Oyun detayları
        public async Task<IActionResult> Details(int id)
        {
            var game = await _context.Games
                .Include(g => g.GameImages)
                .FirstOrDefaultAsync(g => g.GameID == id);

            if (game == null)
                return NotFound();

            ViewBag.GameGenres = await _context.GameGenres
                .Where(gg => gg.GameID == id)
                .Join(
                    _context.Genres,
                    gg => gg.GenreID,
                    g => g.GenreID,
                    (gg, g) => g.GenreName)
                .ToListAsync();

            ViewBag.GamePlatforms = await _context.GamePlatforms
                .Where(gp => gp.GameID == id)
                .Join(
                    _context.Platforms,
                    gp => gp.PlatformID,
                    p => p.PlatformID,
                    (gp, p) => p.PlatformName)
                .ToListAsync();

            // Oyuna ait etiketleri getir
            ViewBag.GameTags = await _context.GameTags
                .Where(gt => gt.GameID == id)
                .Join(
                    _context.Tags,
                    gt => gt.TagID,
                    t => t.TagID,
                    (gt, t) => t.TagName)
                .ToListAsync();

            ViewBag.Reviews = await _context.Reviews
                .Where(r => r.GameID == id)
                .Include(r => r.User)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            return View(game);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleFavorite(int gameId)
        {
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userIdValue == null)
                return Unauthorized();

            int userId = int.Parse(userIdValue);

            var gameExists = await _context.Games
                .AnyAsync(g => g.GameID == gameId);

            if (!gameExists)
                return NotFound();

            var favorite = await _context.Favorites
                .FirstOrDefaultAsync(f =>
                    f.UserID == userId && f.GameID == gameId);

            bool isFavorite;

            if (favorite == null)
            {
                _context.Favorites.Add(new Favorite
                {
                    UserID = userId,
                    GameID = gameId,
                    AddedAt = DateTime.Now
                });

                isFavorite = true;
            }
            else
            {
                _context.Favorites.Remove(favorite);
                isFavorite = false;
            }

            await _context.SaveChangesAsync();

            return Json(new { success = true, isFavorite });
        }

        public async Task<IActionResult> Favorites()
        {
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userIdValue == null)
                return RedirectToAction("Login", "Account");

            int userId = int.Parse(userIdValue);

            var games = await _context.Favorites
                .Where(f => f.UserID == userId)
                .Include(f => f.Game)
                    .ThenInclude(g => g.GameImages)
                .Select(f => f.Game)
                .ToListAsync();

            return View(games);
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}
