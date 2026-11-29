using System.ComponentModel.DataAnnotations;

namespace Tadreebcom.Options
{
    public class RateLimitSettings
    {
        public const string SectionName = "RateLimiting";

        [Range(1, 100_000)] public int GlobalPermitsPerMinute { get; set; } = 120;
        [Range(1, 1_000)] public int AuthPermitsPerMinute { get; set; } = 10;
        [Range(1, 1_000)] public int SensitivePermitsPer15Minutes { get; set; } = 5;
    }

    public static class RateLimitPolicies
    {
        public const string Auth = "auth";            // login and register
        public const string Sensitive = "sensitive";  // change password, delete account
    }
}