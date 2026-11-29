using Application.Common;
using Application.Common.Constants;
using Application.Features.Account;
using Application.Features.Companies;
using Application.Features.Students;
using Application.Interfaces;
using Domain.Enums;
using ErrorOr;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Application.Services
{
    public sealed class AccountService(
        IApplicationDbContext db,
        ICurrentUser currentUser,
        IPasswordHasher hasher,
        IValidator<ChangePasswordRequest> changePasswordValidator,
        IValidator<DeleteAccountRequest> deleteValidator) : IAccountService
    {
        public async Task<ErrorOr<Updated>> ChangePasswordAsync(ChangePasswordRequest request, CancellationToken ct)
        {
            var account = RequireAccount();
            if (account.IsError) return account.Errors;

            var validation = await changePasswordValidator.ValidateAsync(request, ct);
            if (!validation.IsValid) return validation.ToErrors();

            var (role, id) = account.Value;

            if (role == Roles.Student)
            {
                var student = await db.Students.FirstOrDefaultAsync(s => s.Id == id, ct);
                if (student is null) return StudentErrors.NotFound;

                if (!hasher.Verify(request.CurrentPassword, student.PasswordHash))
                    return AccountErrors.PasswordIncorrect;

                student.PasswordHash = hasher.Hash(request.NewPassword);
            }
            else
            {
                var company = await db.TrainingProviders.FirstOrDefaultAsync(p => p.Id == id, ct);
                if (company is null) return CompanyErrors.NotFound;

                if (!hasher.Verify(request.CurrentPassword, company.PasswordHash))
                    return AccountErrors.PasswordIncorrect;

                company.PasswordHash = hasher.Hash(request.NewPassword);
            }

            await db.SaveChangesAsync(ct);
            return Result.Updated;
        }

        public async Task<ErrorOr<Deleted>> DeleteAccountAsync(DeleteAccountRequest request, CancellationToken ct)
        {
            var account = RequireAccount();
            if (account.IsError) return account.Errors;

            var validation = await deleteValidator.ValidateAsync(request, ct);
            if (!validation.IsValid) return validation.ToErrors();

            var (role, id) = account.Value;

            return role == Roles.Student
                ? await DeleteStudentAsync(id, request.Password, ct)
                : await DeleteCompanyAsync(id, request.Password, ct);
        }

        private async Task<ErrorOr<Deleted>> DeleteStudentAsync(int id, string password, CancellationToken ct)
        {
            var student = await db.Students.FirstOrDefaultAsync(s => s.Id == id, ct);
            if (student is null) return StudentErrors.NotFound;

            if (!hasher.Verify(password, student.PasswordHash))
                return AccountErrors.PasswordIncorrect;

            // The student foreign keys are Restrict, so the children are removed explicitly.
            // Everything below is saved in one call, which makes it a single transaction.
            var applications = await db.Applications.Where(a => a.StudentId == id).ToListAsync(ct);
            var saved = await db.SavedInternships.Where(s => s.StudentId == id).ToListAsync(ct);

            // Seats held by this student are released: a Full internship has room again.
            var acceptedInternshipIds = applications
                .Where(a => a.Status == ApplicationStatus.Approved)
                .Select(a => a.InternshipId)
                .ToList();

            if (acceptedInternshipIds.Count > 0)
            {
                var fullInternships = await db.Internships
                    .Where(i => acceptedInternshipIds.Contains(i.Id) && i.Status == InternshipStatus.Full)
                    .ToListAsync(ct);

                foreach (var internship in fullInternships)
                    internship.Status = InternshipStatus.Approved;
            }

            db.Applications.RemoveRange(applications);
            db.SavedInternships.RemoveRange(saved);
            db.Students.Remove(student);

            try
            {
                await db.SaveChangesAsync(ct);
            }
            catch (DbUpdateConcurrencyException)
            {
                return CommonErrors.ConcurrencyConflict;
            }

            return Result.Deleted;
        }

        private async Task<ErrorOr<Deleted>> DeleteCompanyAsync(int id, string password, CancellationToken ct)
        {
            var company = await db.TrainingProviders.FirstOrDefaultAsync(p => p.Id == id, ct);
            if (company is null) return CompanyErrors.NotFound;

            if (!hasher.Verify(password, company.PasswordHash))
                return AccountErrors.PasswordIncorrect;

            // Deleting the company cascades to its internships and their saved items. Applications
            // would cascade too, which would silently erase students' placements, so it is blocked.
            if (await db.Applications.AnyAsync(a => a.Internship.ProviderId == id, ct))
                return AccountErrors.CompanyHasApplications;

            db.TrainingProviders.Remove(company);
            await db.SaveChangesAsync(ct);

            return Result.Deleted;
        }

        // Students and companies only: the admin identity lives in configuration, not in a table.
        private ErrorOr<(string Role, int Id)> RequireAccount()
        {
            if (!currentUser.IsAuthenticated
                || currentUser.UserId is not { } id
                || currentUser.Role is not { } role)
                return CommonErrors.NotAuthenticated;

            if (role == Roles.Admin) return AccountErrors.AdminManagedByConfiguration;
            if (role is not (Roles.Student or Roles.Company)) return CommonErrors.WrongRole;

            return (role, id);
        }
    }
}
