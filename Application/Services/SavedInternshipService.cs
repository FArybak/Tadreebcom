using Application.Common;
using Application.Common.Constants;
using Application.Common.Models;
using Application.Features.Internships;
using Application.Features.SavedInternships;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using ErrorOr;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Application.Services
{
    public sealed class SavedInternshipService(
        IApplicationDbContext db,
        ICurrentUser currentUser,
        TimeProvider timeProvider,
        IValidator<PageRequest> pageValidator) : ISavedInternshipService
    {
        public async Task<ErrorOr<Success>> SaveAsync(int internshipId, CancellationToken ct)
        {
            var studentId = currentUser.RequireUserId(Roles.Student);
            if (studentId.IsError) return studentId.Errors;

            // Same visibility rule as the details page: hidden internships look like missing ones.
            var visible = await db.Internships.AsNoTracking().AnyAsync(i =>
                i.Id == internshipId
                && (i.Status == InternshipStatus.Approved
                    || i.Status == InternshipStatus.Full
                    || i.Status == InternshipStatus.Closed)
                && i.Provider.Status == ProviderStatus.Approved, ct);

            if (!visible) return InternshipErrors.NotFound;

            if (await IsSavedAsync(studentId.Value, internshipId, ct)) return Result.Success;

            db.SavedInternships.Add(new SavedInternship
            {
                StudentId = studentId.Value,
                InternshipId = internshipId
            });

            try
            {
                await db.SaveChangesAsync(ct);
            }
            catch (DbUpdateException)
            {
                // A concurrent identical request won the race: the unique index is the final guard.
                if (await IsSavedAsync(studentId.Value, internshipId, ct)) return Result.Success;
                throw;
            }

            return Result.Success;
        }

        public async Task<ErrorOr<Deleted>> UnsaveAsync(int internshipId, CancellationToken ct)
        {
            var studentId = currentUser.RequireUserId(Roles.Student);
            if (studentId.IsError) return studentId.Errors;

            // Idempotent: removing something that is not saved is not an error.
            await db.SavedInternships
                .Where(s => s.StudentId == studentId.Value && s.InternshipId == internshipId)
                .ExecuteDeleteAsync(ct);

            return Result.Deleted;
        }

        public async Task<ErrorOr<PagedResult<SavedInternshipDto>>> ListMineAsync(
            PageRequest request, CancellationToken ct)
        {
            var studentId = currentUser.RequireUserId(Roles.Student);
            if (studentId.IsError) return studentId.Errors;

            var validation = await pageValidator.ValidateAsync(request, ct);
            if (!validation.IsValid) return validation.ToErrors();

            var today = timeProvider.Today();
            var query = VisibleSavedFor(studentId.Value);

            var total = await query.CountAsync(ct);

            var items = await query
                .OrderByDescending(s => s.CreatedAtUtc)
                .ThenByDescending(s => s.Id)
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(s => new SavedInternshipDto(
                    s.InternshipId, s.Internship.Title, s.Internship.ProviderId,
                    s.Internship.Provider.ProviderName, s.Internship.Location, s.Internship.WorkType,
                    s.Internship.TargetMajor, s.Internship.Status, s.Internship.ApplicationDeadline,
                    s.Internship.ApplicationDeadline != null && s.Internship.ApplicationDeadline < today,
                    s.CreatedAtUtc))
                .ToListAsync(ct);

            return new PagedResult<SavedInternshipDto>(items, request.Page, request.PageSize, total);
        }

        public async Task<ErrorOr<int>> GetMyCountAsync(CancellationToken ct)
        {
            var studentId = currentUser.RequireUserId(Roles.Student);
            if (studentId.IsError) return studentId.Errors;

            return await VisibleSavedFor(studentId.Value).CountAsync(ct);
        }

        // The list and the count share one definition, so the dashboard number always matches the list.
        private IQueryable<SavedInternship> VisibleSavedFor(int studentId) =>
            db.SavedInternships.AsNoTracking().Where(s =>
                s.StudentId == studentId
                && (s.Internship.Status == InternshipStatus.Approved
                    || s.Internship.Status == InternshipStatus.Full
                    || s.Internship.Status == InternshipStatus.Closed)
                && s.Internship.Provider.Status == ProviderStatus.Approved);

        private Task<bool> IsSavedAsync(int studentId, int internshipId, CancellationToken ct) =>
            db.SavedInternships.AnyAsync(s => s.StudentId == studentId && s.InternshipId == internshipId, ct);
    }
}
