using Application.Common.Constants;
using ErrorOr;

namespace Application.Features.Applications
{
    public static class ApplicationErrors
    {
        public static Error NotFound =>
            Error.NotFound("Application.NotFound", "The application was not found.");

        public static Error AlreadyApplied =>
            Error.Conflict("Application.AlreadyApplied", "You already applied to this internship.");

        public static Error TooManyPending =>
            Error.Conflict("Application.TooManyPending",
                $"You can have at most {ApplicationRules.MaxPendingApplications} pending applications at once.");

        public static Error InternshipClosed =>
            Error.Conflict("Application.InternshipClosed", "This internship is closed for applications.");

        public static Error InternshipFull =>
            Error.Conflict("Application.InternshipFull", "This internship has no seats left.");

        public static Error InternshipNotActive =>
            Error.Conflict("Application.InternshipNotActive",
                "Applications can only be decided on approved internships.");

        public static Error AlreadyDecided =>
            Error.Conflict("Application.AlreadyDecided", "This application has already been decided.");

        public static Error CapacityReached =>
            Error.Conflict("Application.CapacityReached", "The internship has reached its maximum number of accepted students.");

        public static Error DeadlinePassed =>
            Error.Conflict("Application.DeadlinePassed", "The application deadline for this internship has passed.");
    }
}
