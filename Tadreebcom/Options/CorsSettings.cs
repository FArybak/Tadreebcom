using System.ComponentModel.DataAnnotations;

namespace Tadreebcom.Options
{
    public static class CorsPolicies
    {
        public const string Frontend = "Frontend";
    }

    public class CorsSettings
    {
        public const string SectionName = "Cors";

        [Required, MinLength(1)]
        public string[] AllowedOrigins { get; set; } = [];
    }
}