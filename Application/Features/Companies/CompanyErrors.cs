using ErrorOr;

namespace Application.Features.Companies
{
    public static class CompanyErrors
    {
        public static Error NotFound =>
            Error.NotFound("Company.NotFound", "The company account was not found.");
    }
}
