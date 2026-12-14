
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NeOynasak.Models;
using System.Security.Claims;

namespace NeOynasak.Controllers
{
    public class UserGameStatusController : Controller
    {
        private readonly NeOynasakContext _context;

        public UserGameStatusController(NeOynasakContext context)
        {
            _context = context;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetStatus(int gameId, string status)
        {
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userIdValue == null)
                return RedirectToAction("Login", "Account");

            var allowedStatuses = new[]
            {
                "Bırakıldı",
                "Tamamlandı",
                "Oynanıyor",
                "Oynanacak"
            };

            if (!allowedStatuses.Contains(status))
                return BadRequest("Geçersiz oyun durumu.");

            int userId = int.Parse(userIdValue);

            var gameExists = await _context.Games
                .AnyAsync(g => g.GameID == gameId);

            if (!gameExists)
                return NotFound();

            var gameStatus = await _context.UserGameStatuses
                .FirstOrDefaultAsync(s =>
                    s.UserID == userId && s.GameID == gameId);

            if (gameStatus == null)
            {
                gameStatus = new UserGameStatus
                {
                    UserID = userId,
                    GameID = gameId,
                    Status = status,
                    UpdatedAt = DateTime.Now
                };

                _context.UserGameStatuses.Add(gameStatus);
            }
            else
            {
                gameStatus.Status = status;
                gameStatus.UpdatedAt = DateTime.Now;
            }

            await _context.SaveChangesAsync();

            return RedirectToAction("Details", "Home", new { id = gameId });
        }

        public async Task<IActionResult> MyGames()
        {
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userIdValue == null)
                return RedirectToAction("Login", "Account");

            int userId = int.Parse(userIdValue);

            var statuses = await _context.UserGameStatuses
                .Where(s => s.UserID == userId)
                .Include(s => s.Game)
                    .ThenInclude(g => g.GameImages)
                .OrderByDescending(s => s.UpdatedAt)
                .ToListAsync();

            return View(statuses);
        }
    }
}
