using ErrorOr;

namespace Application.Features.Internships
{
    public static class InternshipErrors
    {
        public static Error NotFound =>
            Error.NotFound("Internship.NotFound", "The internship was not found.");

        public static Error CompanyNotApproved =>
            Error.Forbidden("Internship.CompanyNotApproved", "Only approved companies can post internships.");

        public static Error HasApplications =>
            Error.Conflict("Internship.HasApplications",
                "This internship already has applications and cannot be deleted. Close it instead.");

        public static Error CannotClose =>
            Error.Conflict("Internship.CannotClose", "Only approved or full internships can be closed.");

        public static Error NotClosed =>
            Error.Conflict("Internship.NotClosed", "Only closed internships can be reopened.");

        public static Error CapacityBelowAccepted(int accepted) =>
            Error.Validation("Internship.CapacityBelowAccepted",
                $"Maximum applicants cannot be lower than the {accepted} students already accepted.");

        public static Error DeadlineInPast =>
            Error.Validation("Internship.DeadlineInPast", "The application deadline cannot be in the past.");
    }
}
