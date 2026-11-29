using Application.Common;
using Application.Features.Account;
using FluentValidation;

namespace Application
{
    public sealed class ChangePasswordRequestValidator : AbstractValidator<ChangePasswordRequest>
    {
        public ChangePasswordRequestValidator()
        {
            RuleFor(x => x.CurrentPassword).NotEmpty().MaximumLength(128);
            RuleFor(x => x.NewPassword).ValidPassword()
                .NotEqual(x => x.CurrentPassword)
                .WithMessage("The new password must be different from the current one.");
        }
    }

    public sealed class DeleteAccountRequestValidator : AbstractValidator<DeleteAccountRequest>
    {
        public DeleteAccountRequestValidator()
        {
            RuleFor(x => x.Password).NotEmpty().MaximumLength(128);
        }
    }
}
