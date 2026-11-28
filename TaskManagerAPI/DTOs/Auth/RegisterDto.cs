using System.ComponentModel.DataAnnotations;

namespace TaskManagerAPI.DTOs.Auth
{
    public class RegisterDto
    {
        [Required]
        [EmailAddress]
        [StringLength(256)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(72, MinimumLength = 8, ErrorMessage = "Password must be between 8 and 72 characters.")]
        public string Password { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string Name { get; set; } = string.Empty;
    }
}
