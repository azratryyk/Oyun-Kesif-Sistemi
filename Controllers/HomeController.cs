
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NeOynasak.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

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

        public async Task<IActionResult> Games(int? genreId, int? platformId)
        {
            var games = _context.Games
                .Include(g => g.GameImages)
                .AsQueryable();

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

            ViewBag.Genres = new SelectList(
                await _context.Genres.ToListAsync(),
                "GenreID", "GenreName", genreId);

            ViewBag.Platforms = new SelectList(
                await _context.Platforms.ToListAsync(),
                "PlatformID", "PlatformName", platformId);

            return View(await games.ToListAsync());
        }

        public async Task<IActionResult> Details(int id)
        {
            var game = await _context.Games
                .Include(g => g.GameImages)
                .FirstOrDefaultAsync(g => g.GameID == id);

            if (game == null)
            {
                return NotFound();
            }

            return View(game);
        }

        public IActionResult Favorites()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}
