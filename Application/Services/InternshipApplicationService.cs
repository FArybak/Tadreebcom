using Application.Common;
using Application.Common.Constants;
using Application.Common.Models;
using Application.Features.Applications;
using Application.Features.Internships;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using ErrorOr;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Application.Services
{
    public sealed class InternshipApplicationService(
       IApplicationDbContext db,
       ICurrentUser currentUser,
       TimeProvider timeProvider,
       IValidator<PageRequest> pageValidator,
       IValidator<ApplicantsRequest> applicantsValidator,
       IValidator<SetApplicationStatusRequest> statusValidator) : IInternshipApplicationService
    {
        // ---------- Student ----------

        public async Task<ErrorOr<Created>> ApplyAsync(int internshipId, CancellationToken ct)
        {
            var studentId = currentUser.RequireUserId(Roles.Student);
            if (studentId.IsError) return studentId.Errors;

            var internship = await db.Internships.AsNoTracking()
                .Where(i => i.Id == internshipId && i.Provider.Status == ProviderStatus.Approved)
                .Select(i => new { i.Status, i.ApplicationDeadline })
                .FirstOrDefaultAsync(ct);

            if (internship is null) return InternshipErrors.NotFound;

            switch (internship.Status)
            {
                case InternshipStatus.Approved: break;
                case InternshipStatus.Full: return ApplicationErrors.InternshipFull;
                case InternshipStatus.Closed: return ApplicationErrors.InternshipClosed;
                default: return InternshipErrors.NotFound;   // Pending or Rejected: not public
            }

            if (internship.ApplicationDeadline is { } deadline && deadline < timeProvider.Today())
                return ApplicationErrors.DeadlinePassed;

            if (await AlreadyAppliedAsync(studentId.Value, internshipId, ct))
                return ApplicationErrors.AlreadyApplied;

            var pending = await db.Applications.CountAsync(
                a => a.StudentId == studentId.Value && a.Status == ApplicationStatus.Pending, ct);
            if (pending >= ApplicationRules.MaxPendingApplications)
                return ApplicationErrors.TooManyPending;

            db.Applications.Add(new InternshipApplication
            {
                StudentId = studentId.Value,
                InternshipId = internshipId,
                Status = ApplicationStatus.Pending
            });

            try
            {
                await db.SaveChangesAsync(ct);
            }
            catch (DbUpdateException)
            {
                // Two identical requests raced: the unique index is the final guard.
                if (await AlreadyAppliedAsync(studentId.Value, internshipId, ct))
                    return ApplicationErrors.AlreadyApplied;
                throw;
            }

            return Result.Created;
        }

        public async Task<ErrorOr<PagedResult<StudentApplicationDto>>> ListMineAsync(
            PageRequest request, CancellationToken ct)
        {
            var studentId = currentUser.RequireUserId(Roles.Student);
            if (studentId.IsError) return studentId.Errors;

            var validation = await pageValidator.ValidateAsync(request, ct);
            if (!validation.IsValid) return validation.ToErrors();

            var query = db.Applications.AsNoTracking().Where(a => a.StudentId == studentId.Value);

            var total = await query.CountAsync(ct);

            var items = await query
                .OrderByDescending(a => a.CreatedAtUtc)
                .ThenByDescending(a => a.Id)
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(a => new StudentApplicationDto(
                    a.Id, a.InternshipId, a.Internship.Title, a.Internship.Provider.ProviderName,
                    a.Status, a.CreatedAtUtc, a.UpdatedAtUtc))
                .ToListAsync(ct);

            return new PagedResult<StudentApplicationDto>(items, request.Page, request.PageSize, total);
        }

        public async Task<ErrorOr<ApplicationStatsDto>> GetMyStatsAsync(CancellationToken ct)
        {
            var studentId = currentUser.RequireUserId(Roles.Student);
            if (studentId.IsError) return studentId.Errors;

            // One grouped query instead of three separate counts.
            var counts = await db.Applications.AsNoTracking()
                .Where(a => a.StudentId == studentId.Value)
                .GroupBy(a => a.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToListAsync(ct);

            int Of(ApplicationStatus status) => counts.FirstOrDefault(c => c.Status == status)?.Count ?? 0;

            var pending = Of(ApplicationStatus.Pending);
            var approved = Of(ApplicationStatus.Approved);
            var rejected = Of(ApplicationStatus.Rejected);

            return new ApplicationStatsDto(pending + approved + rejected, pending, approved, rejected);
        }

        public async Task<ErrorOr<Deleted>> WithdrawAsync(int applicationId, CancellationToken ct)
        {
            var studentId = currentUser.RequireUserId(Roles.Student);
            if (studentId.IsError) return studentId.Errors;

            // Atomic: the Pending check and the delete happen in a single SQL statement.
            var deleted = await db.Applications
                .Where(a => a.Id == applicationId
                            && a.StudentId == studentId.Value
                            && a.Status == ApplicationStatus.Pending)
                .ExecuteDeleteAsync(ct);

            if (deleted > 0) return Result.Deleted;

            // Nothing deleted: either it isn't theirs / doesn't exist, or it was already decided.
            var exists = await db.Applications.AnyAsync(
                a => a.Id == applicationId && a.StudentId == studentId.Value, ct);

            return exists ? ApplicationErrors.AlreadyDecided : ApplicationErrors.NotFound;
        }

        // ---------- Company ----------

        public async Task<ErrorOr<PagedResult<ApplicantDto>>> ListApplicantsAsync(
            int internshipId, ApplicantsRequest request, CancellationToken ct)
        {
            var companyId = currentUser.RequireUserId(Roles.Company);
            if (companyId.IsError) return companyId.Errors;

            var validation = await applicantsValidator.ValidateAsync(request, ct);
            if (!validation.IsValid) return validation.ToErrors();

            // Ownership check: another company's internship looks exactly like a missing one.
            var owns = await db.Internships.AnyAsync(
                i => i.Id == internshipId && i.ProviderId == companyId.Value, ct);
            if (!owns) return InternshipErrors.NotFound;

            var query = db.Applications.AsNoTracking().Where(a => a.InternshipId == internshipId);

            if (request.Status.HasValue)
                query = query.Where(a => a.Status == request.Status.Value);

            var total = await query.CountAsync(ct);

            var items = await query
                .OrderBy(a => a.CreatedAtUtc)          // first come, first served
                .ThenBy(a => a.Id)
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(a => new ApplicantDto(
                    a.Id, a.StudentId, a.Student.FirstName + " " + a.Student.LastName,
                    a.Student.Email, a.Student.PhoneNumber, a.Student.University, a.Student.Major,
                    a.Status, a.CreatedAtUtc))
                .ToListAsync(ct);

            return new PagedResult<ApplicantDto>(items, request.Page, request.PageSize, total);
        }

        public async Task<ErrorOr<Updated>> SetStatusAsync(
            int applicationId, SetApplicationStatusRequest request, CancellationToken ct)
        {
            var companyId = currentUser.RequireUserId(Roles.Company);
            if (companyId.IsError) return companyId.Errors;

            var validation = await statusValidator.ValidateAsync(request, ct);
            if (!validation.IsValid) return validation.ToErrors();

            // Scoped by owner, so a company can only decide applications to its own internships.
            var application = await db.Applications.FirstOrDefaultAsync(
                a => a.Id == applicationId && a.Internship.ProviderId == companyId.Value, ct);
            if (application is null) return ApplicationErrors.NotFound;

            if (application.Status != ApplicationStatus.Pending)
                return ApplicationErrors.AlreadyDecided;

            var internship = await db.Internships.FirstAsync(i => i.Id == application.InternshipId, ct);

            if (internship.Status is InternshipStatus.Pending or InternshipStatus.Rejected)
                return ApplicationErrors.InternshipNotActive;

            if (request.Status == ApplicationStatus.Rejected)
            {
                application.Status = ApplicationStatus.Rejected;
            }
            else
            {
                var accepted = await db.Applications.CountAsync(
                    a => a.InternshipId == internship.Id && a.Status == ApplicationStatus.Approved, ct);

                if (accepted >= internship.MaxApplicants)
                    return ApplicationErrors.CapacityReached;

                application.Status = ApplicationStatus.Approved;

                if (accepted + 1 >= internship.MaxApplicants && internship.Status == InternshipStatus.Approved)
                    internship.Status = InternshipStatus.Full;

                // Always write the internship row on approval, even when its status does not change,
                // so its RowVersion is checked. Two simultaneous approvals then cannot both pass the
                // capacity check: the second one fails with DbUpdateConcurrencyException.
                db.Internships.Update(internship);
            }

            try
            {
                await db.SaveChangesAsync(ct);
            }
            catch (DbUpdateConcurrencyException)
            {
                return CommonErrors.ConcurrencyConflict;
            }

            return Result.Updated;
        }

        // ---------- Helpers ----------

        private Task<bool> AlreadyAppliedAsync(int studentId, int internshipId, CancellationToken ct) =>
            db.Applications.AnyAsync(a => a.StudentId == studentId && a.InternshipId == internshipId, ct);
    }
}