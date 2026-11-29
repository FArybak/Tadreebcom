using Application.Features.Applications;
using Domain.Enums;
using FluentValidation;

namespace Application.Common
{
    public sealed class SetApplicationStatusRequestValidator : AbstractValidator<SetApplicationStatusRequest>
    {
        public SetApplicationStatusRequestValidator()
        {
            RuleFor(x => x.Status)
                .Must(s => s is ApplicationStatus.Approved or ApplicationStatus.Rejected)
                .WithMessage("Status must be Approved or Rejected."); //When a student is applying for an internship, the status is initially set to Pending, for the student only, but the company must choose ONLY Approved or Rejected, and not pending.
        }
    }

    public sealed class ApplicantsRequestValidator : AbstractValidator<ApplicantsRequest>
    {
        public ApplicantsRequestValidator()
        {
            RuleFor(x => x.Status).IsInEnum().When(x => x.Status.HasValue); //since the statuse is nullable first we must check if it has a value FIRST (Status.HasValue), and then check if that value is one of the enums SECOND (.IsInEnum()), else a validation error will occur.
            RuleFor(x => x.Page).ValidPage();
            RuleFor(x => x.PageSize).ValidPageSize();
        }
    }
}
