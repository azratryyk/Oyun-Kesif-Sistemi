
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NeOynasak.Models;
using System.Security.Claims;

namespace NeOynasak.Controllers
{
    public class ReviewsController : Controller
    {
        private readonly NeOynasakContext _context;

        public ReviewsController(NeOynasakContext context)
        {
            _context = context;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int gameId, int rating, string? comment)
        {
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userIdValue == null)
                return RedirectToAction("Login", "Account");

            if (rating < 1 || rating > 5)
                return BadRequest("Puan 1 ile 5 arasında olmalıdır.");

            var gameExists = await _context.Games
                .AnyAsync(g => g.GameID == gameId);

            if (!gameExists)
                return NotFound();

            int userId = int.Parse(userIdValue);

            var review = new Review
            {
                UserID = userId,
                GameID = gameId,
                Rating = rating,
                Comment = comment,
                CreatedAt = DateTime.Now
            };

            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", "Home", new { id = gameId });
        }
    }
}
