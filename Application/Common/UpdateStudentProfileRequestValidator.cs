using Application.Common.Constants.Application.Common.Constants;
using Application.Features.Students;
using FluentValidation;

namespace Application.Common
{
    public sealed class UpdateStudentProfileRequestValidator : AbstractValidator<UpdateStudentProfileRequest>
    {
        public UpdateStudentProfileRequestValidator()
        {
            RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.PhoneNumber).ValidPhone().When(x => !string.IsNullOrWhiteSpace(x.PhoneNumber));
            RuleFor(x => x.University).NotEmpty().MaximumLength(255);
            RuleFor(x => x.Major).NotEmpty().MaximumLength(100).OneOf(Lookups.Majors, "Major");
        }
    }
}
