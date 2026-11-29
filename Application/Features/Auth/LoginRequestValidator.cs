using FluentValidation;

namespace Application.Features.Auth
{
    public sealed class LoginRequestValidator : AbstractValidator<LoginRequest>
    {
        public LoginRequestValidator()
        {
            // Deliberately loose: login must not reveal the password or email rules.
            RuleFor(x => x.Email).NotEmpty().MaximumLength(191);
            RuleFor(x => x.Password).NotEmpty().MaximumLength(128);   // caps the hashing cost of one request
        }
    }
}
