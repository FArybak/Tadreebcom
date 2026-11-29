using Application.Common;
using Application.Common.Constants;
using Application.Common.Constants.Application.Common.Constants;
using Application.Features.Students;
using Application.Interfaces;
using ErrorOr;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Application.Services
{
    public sealed class StudentService(
        IApplicationDbContext db,
        ICurrentUser currentUser,
        IValidator<UpdateStudentProfileRequest> updateValidator) : IStudentService
    {
        public async Task<ErrorOr<StudentProfileDto>> GetProfileAsync(CancellationToken ct)
        {
            var userId = currentUser.RequireUserId(Roles.Student);
            if (userId.IsError) return userId.Errors;

            var profile = await db.Students.AsNoTracking()
                .Where(s => s.Id == userId.Value)
                .Select(s => new StudentProfileDto(
                    s.Username, s.FirstName, s.LastName, s.Email,
                    s.PhoneNumber, s.University, s.Major))
                .FirstOrDefaultAsync(ct);

            if (profile is null) return StudentErrors.NotFound;
            return profile;
        }

        public async Task<ErrorOr<Updated>> UpdateProfileAsync(UpdateStudentProfileRequest request, CancellationToken ct)
        {
            var userId = currentUser.RequireUserId(Roles.Student);
            if (userId.IsError) return userId.Errors;

            var validation = await updateValidator.ValidateAsync(request, ct);
            if (!validation.IsValid) return validation.ToErrors();

            var student = await db.Students.FirstOrDefaultAsync(s => s.Id == userId.Value, ct);
            if (student is null) return StudentErrors.NotFound;

            student.FirstName = request.FirstName.Trim();
            student.LastName = request.LastName.Trim();
            student.PhoneNumber = string.IsNullOrWhiteSpace(request.PhoneNumber) ? null : request.PhoneNumber.Trim();
            student.University = request.University.Trim();
            student.Major = Lookups.Match(Lookups.Majors, request.Major)!;

            await db.SaveChangesAsync(ct);
            return Result.Updated;
        }
    }
}
