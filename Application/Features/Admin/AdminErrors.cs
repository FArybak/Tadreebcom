using ErrorOr;

namespace Application.Features.Admin
{
    public static class AdminErrors
    {
        public static Error InternshipClosedByCompany =>
            Error.Conflict("Admin.InternshipClosedByCompany",
                "This internship was closed by its company. Only the company can reopen it.");
    }
}