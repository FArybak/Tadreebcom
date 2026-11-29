using Application.Common;
using Application.Common.Constants.Application.Common.Constants;
using FluentValidation;

namespace Application.Features.Auth
{
    public sealed class RegisterCompanyRequestValidator : AbstractValidator<RegisterCompanyRequest>
    {
        public RegisterCompanyRequestValidator()
        {
            RuleFor(x => x.CompanyName).NotEmpty().MaximumLength(255);
            RuleFor(x => x.Email).ValidEmail();
            RuleFor(x => x.PhoneNumber).ValidPhone().When(x => !string.IsNullOrWhiteSpace(x.PhoneNumber));
            RuleFor(x => x.Password).ValidPassword();
            RuleFor(x => x.City).NotEmpty().MaximumLength(100).OneOf(Lookups.Cities, "City");
            RuleFor(x => x.Industry).NotEmpty().MaximumLength(100).OneOf(Lookups.Industries, "Industry");
            RuleFor(x => x.Website).ValidHttpUrl().When(x => !string.IsNullOrWhiteSpace(x.Website));
        }
    }
}
