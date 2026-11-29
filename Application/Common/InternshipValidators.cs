using Application.Common.Constants.Application.Common.Constants;
using Application.Features.Internships;
using FluentValidation;

namespace Application.Common
{
    public sealed class SaveInternshipRequestValidator : AbstractValidator<SaveInternshipRequest>
    {
        public SaveInternshipRequestValidator()
        {
            RuleFor(x => x.Title).NotEmpty().MaximumLength(255);
            RuleFor(x => x.TrainingNature).MaximumLength(5000);
            RuleFor(x => x.Location).NotEmpty().OneOf(Lookups.Cities, "Location");
            RuleFor(x => x.WorkType).NotEmpty().OneOf(Lookups.WorkTypes, "Work type");
            RuleFor(x => x.Category).MaximumLength(255);
            RuleFor(x => x.TargetMajor).NotEmpty().OneOf(Lookups.Majors, "Target major");
            RuleFor(x => x.MaxApplicants).InclusiveBetween(1, 1000);
        }
    }

    public sealed class InternshipSearchRequestValidator : AbstractValidator<InternshipSearchRequest>
    {
        public InternshipSearchRequestValidator()
        {
            // Filters are deliberately lenient: an unknown value simply matches nothing.
            RuleFor(x => x.Keyword).MaximumLength(100);
            RuleFor(x => x.Major).MaximumLength(100);
            RuleFor(x => x.City).MaximumLength(100);
            RuleFor(x => x.WorkType).MaximumLength(50);
            RuleFor(x => x.Page).ValidPage();
            RuleFor(x => x.PageSize).ValidPageSize();
        }
    }
}
