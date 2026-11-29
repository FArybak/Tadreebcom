using System.ComponentModel.DataAnnotations;

namespace Application.Common.Settings
{
    public class AdminSettings
    {
        public const string SectionName = "Admin";

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;
    }
}
