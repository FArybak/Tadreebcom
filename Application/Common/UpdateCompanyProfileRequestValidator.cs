using Application.Common.Constants.Application.Common.Constants;
using Application.Features.Companies;
using FluentValidation;

namespace Application.Common
{
    public sealed class UpdateCompanyProfileRequestValidator : AbstractValidator<UpdateCompanyProfileRequest>
    {
        public UpdateCompanyProfileRequestValidator()
        {
            RuleFor(x => x.CompanyName).NotEmpty().MaximumLength(255);
            RuleFor(x => x.PhoneNumber).ValidPhone().When(x => !string.IsNullOrWhiteSpace(x.PhoneNumber));
            RuleFor(x => x.Website).ValidHttpUrl().When(x => !string.IsNullOrWhiteSpace(x.Website));
            RuleFor(x => x.Industry).NotEmpty().MaximumLength(100).OneOf(Lookups.Industries, "Industry");
            RuleFor(x => x.City).NotEmpty().MaximumLength(100).OneOf(Lookups.Cities, "City");
            RuleFor(x => x.Description).MaximumLength(2000);
        }
    }

    public sealed class CompanySearchRequestValidator : AbstractValidator<CompanySearchRequest>
    {
        public CompanySearchRequestValidator()
        {
            // Filters are lenient: an unknown value simply matches nothing.
            RuleFor(x => x.Keyword).MaximumLength(100);
            RuleFor(x => x.City).MaximumLength(100);
            RuleFor(x => x.Industry).MaximumLength(100);
            RuleFor(x => x.Page).ValidPage();
            RuleFor(x => x.PageSize).ValidPageSize();
        }
    }
}
