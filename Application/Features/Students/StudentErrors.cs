using ErrorOr;

namespace Application.Features.Students
{
    public static class StudentErrors
    {
        public static Error NotFound =>
            Error.NotFound("Student.NotFound", "The student account was not found.");
    }
}
