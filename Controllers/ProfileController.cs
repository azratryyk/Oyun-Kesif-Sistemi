using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NeOynasak.Models;
using NeOynasak.Models.ViewModels;
using System.Security.Claims;

namespace NeOynasak.Controllers
{
    public class ProfileController : Controller
    {
        private readonly NeOynasakContext _context;
        private readonly IWebHostEnvironment _environment;

        public ProfileController(
            NeOynasakContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // Herkese açık profil sayfası
        [HttpGet]
        public async Task<IActionResult> Index(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return NotFound();

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username);

            if (user == null)
                return NotFound();

            var statuses = await _context.UserGameStatuses
                .Where(s => s.UserID == user.UserID)
                .Include(s => s.Game)
                    .ThenInclude(g => g.GameImages)
                .OrderByDescending(s => s.UpdatedAt)
                .ToListAsync();

            var reviews = await _context.Reviews
                .Where(r => r.UserID == user.UserID)
                .Include(r => r.Game)
                .OrderByDescending(r => r.CreatedAt)
                .Take(10)
                .ToListAsync();

            var currentUserId =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            var model = new ProfileViewModel
            {
                User = user,
                GameStatuses = statuses,
                Reviews = reviews,
                IsOwner = currentUserId == user.UserID.ToString()
            };

            return View(model);
        }

        // Profil düzenleme sayfası
        [HttpGet]
        public async Task<IActionResult> Edit()
        {
            var userIdValue =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userIdValue == null)
                return RedirectToAction("Login", "Account");

            int userId = int.Parse(userIdValue);

            var user = await _context.Users.FindAsync(userId);

            if (user == null)
                return NotFound();

            ViewBag.ProfileImagePath = user.ProfileImagePath;

            var model = new EditProfileViewModel
            {
                Username = user.Username,
                Bio = user.Bio
            };

            return View(model);
        }

        // Profil bilgilerini kaydetme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditProfileViewModel model)
        {
            var userIdValue =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userIdValue == null)
                return RedirectToAction("Login", "Account");

            int userId = int.Parse(userIdValue);

            var user = await _context.Users.FindAsync(userId);

            if (user == null)
                return NotFound();

            ViewBag.ProfileImagePath = user.ProfileImagePath;

            if (!ModelState.IsValid)
                return View(model);

            bool usernameExists = await _context.Users.AnyAsync(u =>
                u.UserID != userId &&
                u.Username == model.Username);

            if (usernameExists)
            {
                ModelState.AddModelError(
                    "Username",
                    "Bu kullanıcı adı zaten kullanılıyor.");

                return View(model);
            }

            string? newImagePath = null;
            string? oldImagePath = user.ProfileImagePath;

            if (model.ProfileImage != null &&
                model.ProfileImage.Length > 0)
            {
                var allowedExtensions = new[]
                {
                    ".jpg", ".jpeg", ".png", ".webp"
                };

                var extension = Path.GetExtension(
                    model.ProfileImage.FileName).ToLowerInvariant();

                var allowedContentTypes = new[]
                {
                    "image/jpeg",
                    "image/png",
                    "image/webp"
                };

                if (!allowedExtensions.Contains(extension) ||
                    !allowedContentTypes.Contains(
                        model.ProfileImage.ContentType.ToLowerInvariant()))
                {
                    ModelState.AddModelError(
                        "ProfileImage",
                        "Sadece JPG, PNG ve WEBP görseller yüklenebilir.");

                    return View(model);
                }

                if (model.ProfileImage.Length > 2 * 1024 * 1024)
                {
                    ModelState.AddModelError(
                        "ProfileImage",
                        "Profil fotoğrafı en fazla 2 MB olabilir.");

                    return View(model);
                }

                var uploadFolder = Path.Combine(
                    _environment.WebRootPath,
                    "uploads",
                    "profiles");

                Directory.CreateDirectory(uploadFolder);

                var fileName = Guid.NewGuid().ToString("N") + extension;

                var filePath = Path.Combine(uploadFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await model.ProfileImage.CopyToAsync(stream);
                }

                newImagePath = "/uploads/profiles/" + fileName;
                user.ProfileImagePath = newImagePath;
            }
            else if (model.RemoveProfileImage)
            {
                user.ProfileImagePath = null;
            }

            user.Username = model.Username.Trim();
            user.Bio = string.IsNullOrWhiteSpace(model.Bio)
                ? null
                : model.Bio.Trim();

            await _context.SaveChangesAsync();

            // Eski fotoğrafı yeni kayıt başarılı olduktan sonra sil.
            if (oldImagePath != null &&
                (newImagePath != null || model.RemoveProfileImage))
            {
                DeleteProfileImage(oldImagePath);
            }

            // Kullanıcı adı değiştiyse oturum bilgisini yenile.
            var claims = new List<Claim>
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    user.UserID.ToString()),

                new Claim(
                    ClaimTypes.Name,
                    user.Username),

                new Claim(
                    ClaimTypes.Email,
                    user.Email)
            };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal);

            return RedirectToAction(
                "Index",
                new { username = user.Username });
        }

        private void DeleteProfileImage(string imagePath)
        {
            if (!imagePath.StartsWith(
                "/uploads/profiles/",
                StringComparison.OrdinalIgnoreCase))
                return;

            var fileName = Path.GetFileName(imagePath);

            var fullPath = Path.Combine(
                _environment.WebRootPath,
                "uploads",
                "profiles",
                fileName);

            if (System.IO.File.Exists(fullPath))
                System.IO.File.Delete(fullPath);
        }
    }
}