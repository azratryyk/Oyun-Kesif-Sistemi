using System.ComponentModel.DataAnnotations;

namespace NeOynasak.Models.ViewModels
{
    public class EditProfileViewModel
    {
        [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
        [StringLength(30, MinimumLength = 3,
            ErrorMessage = "Kullanıcı adı 3-30 karakter arasında olmalıdır.")]
        public string Username { get; set; } = string.Empty;

        [StringLength(250,
            ErrorMessage = "Biyografi en fazla 250 karakter olabilir.")]
        public string? Bio { get; set; }

        public IFormFile? ProfileImage { get; set; }

        public bool RemoveProfileImage { get; set; }
    }
}