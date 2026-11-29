using System.Text;

namespace Application.Common
{
    public static class StringExtensions
    {
        public static string NormalizeEmail(this string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return string.Empty; // Prevents NullReferenceExceptions
            }

            return email.Trim().ToLowerInvariant(); //Trim the sides of the email inputed and make it lowercase
        }

        public static string? TrimToNull(this string? value) =>
            string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        public static string ToSlug(this string value)
        {
            var sb = new StringBuilder(value.Length);
            var lastWasDash = true;

            foreach (var c in value.Trim().ToLowerInvariant())
            {
                if (char.IsLetterOrDigit(c)) { sb.Append(c); lastWasDash = false; }
                else if (!lastWasDash) { sb.Append('-'); lastWasDash = true; }
            }

            return sb.ToString().TrimEnd('-');
        }

    }
}