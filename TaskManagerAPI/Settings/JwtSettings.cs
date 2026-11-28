using System.ComponentModel.DataAnnotations;
namespace TaskManagerAPI.Settings
{
    public class JwtSettings
    {
        [Required]
        [MinLength(32)]
        public string Key { get; set; } = string.Empty;
        [Required]
        public string Issuer { get; set; }= string.Empty;
        [Required]
        public string Audience { get; set; } = string.Empty;
        public int ExpiryMinutes { get; set; }
    }
}
