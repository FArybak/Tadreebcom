using Application.Common;
using Application.Common.Constants.Application.Common.Constants;
using FluentValidation;

namespace Application.Features.Auth
{
    public sealed class RegisterStudentRequestValidator : AbstractValidator<RegisterStudentRequest>
    {
        public RegisterStudentRequestValidator()
        {
            RuleFor(x => x.Username).NotEmpty().MinimumLength(3).MaximumLength(100)
                .Matches("^[a-zA-Z0-9._-]+$").WithMessage("Username may only contain letters, digits, '.', '_' and '-'.");
            RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Email).ValidEmail();
            RuleFor(x => x.PhoneNumber).ValidPhone().When(x => !string.IsNullOrWhiteSpace(x.PhoneNumber));
            RuleFor(x => x.Password).ValidPassword();
            RuleFor(x => x.University).NotEmpty().MaximumLength(255);
            RuleFor(x => x.Major).NotEmpty().MaximumLength(100).OneOf(Lookups.Majors, "Major");
        }
    }
}