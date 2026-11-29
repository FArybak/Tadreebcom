using Application.Common;
using Application.Features.Admin;
using Domain.Enums;
using FluentValidation;

namespace Application
{
    public sealed class AdminCompaniesRequestValidator : AbstractValidator<AdminCompaniesRequest>
    {
        public AdminCompaniesRequestValidator()
        {
            RuleFor(x => x.Status).IsInEnum().When(x => x.Status.HasValue);
            RuleFor(x => x.Keyword).MaximumLength(100);
            RuleFor(x => x.Page).ValidPage();
            RuleFor(x => x.PageSize).ValidPageSize();
        }
    }

    public sealed class SetCompanyStatusRequestValidator : AbstractValidator<SetCompanyStatusRequest>
    {
        public SetCompanyStatusRequestValidator()
        {
            RuleFor(x => x.Status)
                .Must(s => s is ProviderStatus.Approved or ProviderStatus.Rejected)
                .WithMessage("Status must be Approved or Rejected.");
        }
    }

    public sealed class AdminInternshipsRequestValidator : AbstractValidator<AdminInternshipsRequest>
    {
        public AdminInternshipsRequestValidator()
        {
            RuleFor(x => x.Status).IsInEnum().When(x => x.Status.HasValue);
            RuleFor(x => x.CompanyId).GreaterThan(0).When(x => x.CompanyId.HasValue);
            RuleFor(x => x.Keyword).MaximumLength(100);
            RuleFor(x => x.Page).ValidPage();
            RuleFor(x => x.PageSize).ValidPageSize();
        }
    }

    public sealed class SetInternshipStatusRequestValidator : AbstractValidator<SetInternshipStatusRequest>
    {
        public SetInternshipStatusRequestValidator()
        {
            RuleFor(x => x.Status)
                .Must(s => s is InternshipStatus.Approved or InternshipStatus.Rejected)
                .WithMessage("Status must be Approved or Rejected.");
        }
    }

    public sealed class AdminStudentsRequestValidator : AbstractValidator<AdminStudentsRequest>
    {
        public AdminStudentsRequestValidator()
        {
            RuleFor(x => x.Keyword).MaximumLength(100);
            RuleFor(x => x.Major).MaximumLength(100);
            RuleFor(x => x.Page).ValidPage();
            RuleFor(x => x.PageSize).ValidPageSize();
        }
    }

    public sealed class AdminApplicationsRequestValidator : AbstractValidator<AdminApplicationsRequest>
    {
        private static readonly DateOnly MinDate = new(2000, 1, 1);
        private static readonly DateOnly MaxDate = new(2100, 1, 1);

        public AdminApplicationsRequestValidator()
        {
            RuleFor(x => x.Status).IsInEnum().When(x => x.Status.HasValue);
            RuleFor(x => x.CompanyId).GreaterThan(0).When(x => x.CompanyId.HasValue);
            RuleFor(x => x.InternshipId).GreaterThan(0).When(x => x.InternshipId.HasValue);
            RuleFor(x => x.StudentId).GreaterThan(0).When(x => x.StudentId.HasValue);
            RuleFor(x => x.Keyword).MaximumLength(100);

            RuleFor(x => x.From).Must(InRange).WithMessage("From date is out of range.")
                .When(x => x.From.HasValue);
            RuleFor(x => x.To).Must(InRange).WithMessage("To date is out of range.")
                .When(x => x.To.HasValue);
            RuleFor(x => x.To).Must((request, to) => to >= request.From)
                .WithMessage("To date cannot be earlier than From date.")
                .When(x => x.From.HasValue && x.To.HasValue);

            RuleFor(x => x.Page).ValidPage();
            RuleFor(x => x.PageSize).ValidPageSize();
        }

        private static bool InRange(DateOnly? date) => date is { } value && value >= MinDate && value <= MaxDate;
    }
}
