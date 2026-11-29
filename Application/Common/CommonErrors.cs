using Application.Common.Constants;
using ErrorOr;

namespace Application.Common
{
    public static class CommonErrors
    {
        public static Error NotAuthenticated =>
            Error.Unauthorized("Auth.NotAuthenticated", "You must be logged in.");

        public static Error WrongRole =>
            Error.Forbidden("Auth.WrongRole", "You do not have permission to perform this action.");

        public static Error ConcurrencyConflict =>
            Error.Conflict("Common.ConcurrencyConflict",
                "The data was changed by someone else at the same time. Please try again.");

        public static Error ExportTooLarge =>
        Error.Validation("Common.ExportTooLarge",
            $"The report has more than {ApplicationRules.MaxExportRows} rows. Narrow the filters (for example a shorter date range) and try again.");
    }
}
