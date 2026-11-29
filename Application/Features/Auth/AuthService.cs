using Application.Common;
using Application.Common.Constants;
using Application.Common.Constants.Application.Common.Constants;
using Application.Common.Settings;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using ErrorOr;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Application.Features.Auth
{
    public sealed class AuthService(
        IApplicationDbContext db,
        IPasswordHasher hasher,
        IJwtTokenService jwt,
        IOptions<AdminSettings> adminOptions,
        IValidator<RegisterStudentRequest> studentValidator,
        IValidator<RegisterCompanyRequest> companyValidator,
        IValidator<LoginRequest> loginValidator) : IAuthService
    {
        // Used to spend the same hashing time when an email is unknown (see LoginAsync).
        private static string? _dummyHash;
        private string DummyHash => _dummyHash ??= hasher.Hash(Guid.NewGuid().ToString());

        public async Task<ErrorOr<Created>> RegisterStudentAsync(RegisterStudentRequest request, CancellationToken ct)
        {
            var validation = await studentValidator.ValidateAsync(request, ct);
            if (!validation.IsValid) return validation.ToErrors();

            var email = request.Email.NormalizeEmail();
            var username = request.Username.Trim();

            if (await IsEmailTakenAsync(email, ct)) return AuthErrors.EmailTaken;
            if (await db.Students.AnyAsync(s => s.Username == username, ct)) return AuthErrors.UsernameTaken;

            db.Students.Add(new Student
            {
                Username = username,
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                Email = email,
                PhoneNumber = request.PhoneNumber?.Trim(),
                University = request.University.Trim(),
                Major = Lookups.Match(Lookups.Majors, request.Major)!,
                PasswordHash = hasher.Hash(request.Password)
            });

            try
            {
                await db.SaveChangesAsync(ct);
            }
            catch (DbUpdateException)
            {
                // Lost a race with a concurrent registration: the unique indexes are the final guard.
                if (await IsEmailTakenAsync(email, ct)) return AuthErrors.EmailTaken;
                if (await db.Students.AnyAsync(s => s.Username == username, ct)) return AuthErrors.UsernameTaken;
                throw;
            }

            return Result.Created;
        }

        public async Task<ErrorOr<Created>> RegisterCompanyAsync(RegisterCompanyRequest request, CancellationToken ct)
        {
            var validation = await companyValidator.ValidateAsync(request, ct);
            if (!validation.IsValid) return validation.ToErrors();

            var email = request.Email.NormalizeEmail();

            if (await IsEmailTakenAsync(email, ct)) return AuthErrors.EmailTaken;

            db.TrainingProviders.Add(new TrainingProvider
            {
                ProviderName = request.CompanyName.Trim(),
                ProviderType = Lookups.Match(Lookups.Industries, request.Industry)!,
                Location = Lookups.Match(Lookups.Cities, request.City)!,
                Website = string.IsNullOrWhiteSpace(request.Website) ? null : request.Website.Trim(),
                ContactEmail = email,
                PhoneNumber = request.PhoneNumber?.Trim(),
                PasswordHash = hasher.Hash(request.Password),
                Status = ProviderStatus.Pending          // waits for admin approval
            });

            try
            {
                await db.SaveChangesAsync(ct);
            }
            catch (DbUpdateException)
            {
                if (await IsEmailTakenAsync(email, ct)) return AuthErrors.EmailTaken;
                throw;
            }

            return Result.Created;
        }

        public async Task<ErrorOr<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken ct)
        {
            var validation = await loginValidator.ValidateAsync(request, ct);
            if (!validation.IsValid) return validation.ToErrors();

            var email = request.Email.NormalizeEmail();
            var admin = adminOptions.Value;

            // Admin: a configuration identity, not a database row
            if (email == admin.Email.NormalizeEmail())
            {
                if (!hasher.Verify(request.Password, admin.PasswordHash))
                    return AuthErrors.InvalidCredentials;

                return Issue(0, email, Roles.Admin, "Admin");
            }

            // Student
            var student = await db.Students.AsNoTracking()
                .Where(s => s.Email == email)
                .Select(s => new { s.Id, s.FirstName, s.PasswordHash })
                .FirstOrDefaultAsync(ct);

            if (student is not null)
            {
                if (!hasher.Verify(request.Password, student.PasswordHash))
                    return AuthErrors.InvalidCredentials;

                return Issue(student.Id, email, Roles.Student, student.FirstName);
            }

            // Company
            var company = await db.TrainingProviders.AsNoTracking()
                .Where(p => p.ContactEmail == email)
                .Select(p => new { p.Id, p.ProviderName, p.PasswordHash, p.Status })
                .FirstOrDefaultAsync(ct);

            if (company is not null)
            {
                if (!hasher.Verify(request.Password, company.PasswordHash))
                    return AuthErrors.InvalidCredentials;

                // The approval status is only revealed after the password was correct.
                if (company.Status == ProviderStatus.Pending) return AuthErrors.CompanyPending;
                if (company.Status == ProviderStatus.Rejected) return AuthErrors.CompanyRejected;

                return Issue(company.Id, email, Roles.Company, company.ProviderName);
            }

            // Unknown email: do the same amount of hashing work, so response time
            // does not reveal which emails are registered.
            hasher.Verify(request.Password, DummyHash);
            return AuthErrors.InvalidCredentials;
        }

        // One email identifies exactly one account across all three roles.
        private async Task<bool> IsEmailTakenAsync(string email, CancellationToken ct)
        {
            if (email == adminOptions.Value.Email.NormalizeEmail()) return true;

            return await db.Students.AnyAsync(s => s.Email == email, ct)
                || await db.TrainingProviders.AnyAsync(p => p.ContactEmail == email, ct);
        }

        private AuthResponse Issue(int userId, string email, string role, string displayName)
        {
            var token = jwt.Generate(userId, email, role);
            return new AuthResponse(token.Token, token.ExpiresAtUtc, role, displayName);
        }
    }
}