using System.ComponentModel.DataAnnotations;

namespace Infrastructure.Authentication
{
    public class JwtSettings
    {
        public const string SectionName = "Jwt";

        [Required]
        public string Issuer { get; set; } = string.Empty;

        [Required]
        public string Audience { get; set; } = string.Empty;

        [Required, MinLength(32)]
        public string Key { get; set; } = string.Empty;

        [Range(1, 10080)]
        public int ExpiryMinutes { get; set; } = 480;
    }
}
