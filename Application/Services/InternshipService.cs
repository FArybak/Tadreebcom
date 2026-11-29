using Application.Common;
using Application.Common.Constants;
using Application.Common.Constants.Application.Common.Constants;
using Application.Common.Models;
using Application.Features.Internships;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using ErrorOr;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Application.Services
{
    public sealed class InternshipService(
        IApplicationDbContext db,
        ICurrentUser currentUser,
        TimeProvider timeProvider,
        IValidator<InternshipSearchRequest> searchValidator,
        IValidator<PageRequest> pageValidator,
        IValidator<SaveInternshipRequest> saveValidator) : IInternshipService
    {
        private const int SummaryLength = 200;

        // ---------- Public ----------

        public async Task<ErrorOr<PagedResult<InternshipListItemDto>>> SearchAsync(
            InternshipSearchRequest request, CancellationToken ct)
        {
            var validation = await searchValidator.ValidateAsync(request, ct);
            if (!validation.IsValid) return validation.ToErrors();

            var today = timeProvider.Today();
            var studentId = currentUser.Role == Roles.Student ? currentUser.UserId ?? 0 : 0;

            var query = db.Internships.AsNoTracking()
                .Where(i => (i.Status == InternshipStatus.Approved || i.Status == InternshipStatus.Full)
                            && i.Provider.Status == ProviderStatus.Approved
                            && (i.ApplicationDeadline == null || i.ApplicationDeadline >= today));

            if (!string.IsNullOrWhiteSpace(request.Keyword))
            {
                var keyword = request.Keyword.Trim();
                query = query.Where(i => i.Title.Contains(keyword)
                    || (i.Category != null && i.Category.Contains(keyword))
                    || i.Provider.ProviderName.Contains(keyword));
            }

            if (!string.IsNullOrWhiteSpace(request.Major))
            {
                var major = request.Major.Trim();
                query = query.Where(i => i.TargetMajor == major);
            }

            if (!string.IsNullOrWhiteSpace(request.City))
            {
                var city = request.City.Trim();
                query = query.Where(i => i.Location == city);
            }

            if (!string.IsNullOrWhiteSpace(request.WorkType))
            {
                var workType = request.WorkType.Trim();
                query = query.Where(i => i.WorkType == workType);
            }

            var total = await query.CountAsync(ct);

            var items = await query
                .OrderByDescending(i => i.CreatedAtUtc)
                .ThenByDescending(i => i.Id)
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(i => new InternshipListItemDto(
                    i.Id, i.Title, i.ProviderId, i.Provider.ProviderName,
                    i.Location, i.WorkType, i.Category, i.TargetMajor,
                    i.TrainingNature == null ? null
                        : i.TrainingNature.Length > SummaryLength
                            ? i.TrainingNature.Substring(0, SummaryLength)
                            : i.TrainingNature,
                    i.MaxApplicants,
                    i.Applications.Count(a => a.Status == ApplicationStatus.Approved),
                    i.Status, i.CreatedAtUtc, i.ApplicationDeadline, i.SavedByStudents.Any(s => s.StudentId == studentId),
                    i.Applications.Any(a => a.StudentId == studentId)))
                .ToListAsync(ct);

            return new PagedResult<InternshipListItemDto>(items, request.Page, request.PageSize, total);
        }

        public async Task<ErrorOr<InternshipDetailsDto>> GetByIdAsync(int id, CancellationToken ct)
        {
            var isAdmin = currentUser.Role == Roles.Admin;
            int? ownerId = currentUser.Role == Roles.Company ? currentUser.UserId : null;
            var today = timeProvider.Today();
            var studentId = currentUser.Role == Roles.Student ? currentUser.UserId ?? 0 : 0;

            // Visible to everyone once approved; always visible to its owner and to the admin.
            // Anything else is reported as NotFound, so hidden internships are not revealed.
            var dto = await db.Internships.AsNoTracking()
                .Where(i => i.Id == id)
                .Where(i => isAdmin
                    || i.ProviderId == ownerId
                    || ((i.Status == InternshipStatus.Approved
                         || i.Status == InternshipStatus.Full
                         || i.Status == InternshipStatus.Closed)
                        && i.Provider.Status == ProviderStatus.Approved))
                .Select(i => new InternshipDetailsDto(
                    i.Id, i.Title, i.TrainingNature, i.Location, i.WorkType, i.Category,
                    i.TargetMajor, i.MaxApplicants,
                    i.Applications.Count(a => a.Status == ApplicationStatus.Approved),
                    i.Status, i.CreatedAtUtc,
                    i.ProviderId, i.Provider.ProviderName, i.Provider.ProviderType, i.Provider.Website, i.ApplicationDeadline,
                    i.ApplicationDeadline != null && i.ApplicationDeadline < today, i.SavedByStudents.Any(s => s.StudentId == studentId),
                    i.Applications.Any(a => a.StudentId == studentId)))
                .FirstOrDefaultAsync(ct);

            if (dto is null) return InternshipErrors.NotFound;
            return dto;
        }

        // ---------- Company ----------

        public async Task<ErrorOr<PagedResult<CompanyInternshipDto>>> ListMineAsync(
            PageRequest request, CancellationToken ct)
        {
            var companyId = currentUser.RequireUserId(Roles.Company);
            if (companyId.IsError) return companyId.Errors;

            var validation = await pageValidator.ValidateAsync(request, ct);
            if (!validation.IsValid) return validation.ToErrors();

            var query = db.Internships.AsNoTracking().Where(i => i.ProviderId == companyId.Value);

            var total = await query.CountAsync(ct);

            var items = await query
                .OrderByDescending(i => i.CreatedAtUtc)
                .ThenByDescending(i => i.Id)
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(i => new CompanyInternshipDto(
                    i.Id, i.Title, i.TargetMajor, i.Location, i.WorkType, i.Status, i.MaxApplicants,
                    i.Applications.Count(),
                    i.Applications.Count(a => a.Status == ApplicationStatus.Approved),
                    i.CreatedAtUtc, i.ApplicationDeadline))
                .ToListAsync(ct);

            return new PagedResult<CompanyInternshipDto>(items, request.Page, request.PageSize, total);
        }

        public async Task<ErrorOr<int>> CreateAsync(SaveInternshipRequest request, CancellationToken ct)
        {
            var companyId = currentUser.RequireUserId(Roles.Company);
            if (companyId.IsError) return companyId.Errors;

            var validation = await saveValidator.ValidateAsync(request, ct);
            if (!validation.IsValid) return validation.ToErrors();

            // The token can outlive an admin decision, so approval is re-checked on every post.
            var isApproved = await db.TrainingProviders
                .AnyAsync(p => p.Id == companyId.Value && p.Status == ProviderStatus.Approved, ct);
            if (!isApproved) return InternshipErrors.CompanyNotApproved;

            var internship = new Internship { ProviderId = companyId.Value, Status = InternshipStatus.Pending };
            Apply(internship, request);

            if (request.ApplicationDeadline < timeProvider.Today())
                return InternshipErrors.DeadlineInPast;

            db.Internships.Add(internship);
            await db.SaveChangesAsync(ct);

            return internship.Id;
        }

        public async Task<ErrorOr<Updated>> UpdateAsync(int id, SaveInternshipRequest request, CancellationToken ct)
        {
            var companyId = currentUser.RequireUserId(Roles.Company);
            if (companyId.IsError) return companyId.Errors;

            var validation = await saveValidator.ValidateAsync(request, ct);
            if (!validation.IsValid) return validation.ToErrors();

            var internship = await FindOwnedAsync(id, companyId.Value, ct);
            if (internship is null) return InternshipErrors.NotFound;

            var accepted = await CountAcceptedAsync(id, ct);
            if (request.MaxApplicants < accepted) return InternshipErrors.CapacityBelowAccepted(accepted);

            if (request.ApplicationDeadline.HasValue
                 && request.ApplicationDeadline != internship.ApplicationDeadline
                 && request.ApplicationDeadline < timeProvider.Today())
                return InternshipErrors.DeadlineInPast;

            Apply(internship, request);

            internship.Status = internship.Status switch
            {
                InternshipStatus.Rejected => InternshipStatus.Pending,   // editing resubmits it for review
                InternshipStatus.Approved or InternshipStatus.Full =>
                    accepted >= internship.MaxApplicants ? InternshipStatus.Full : InternshipStatus.Approved,
                _ => internship.Status
            };

            await db.SaveChangesAsync(ct);
            return Result.Updated;
        }

        public async Task<ErrorOr<Deleted>> DeleteAsync(int id, CancellationToken ct)
        {
            var companyId = currentUser.RequireUserId(Roles.Company);
            if (companyId.IsError) return companyId.Errors;

            var internship = await FindOwnedAsync(id, companyId.Value, ct);
            if (internship is null) return InternshipErrors.NotFound;

            // The foreign key would cascade and erase students' applications, so this is blocked.
            if (await db.Applications.AnyAsync(a => a.InternshipId == id, ct))
                return InternshipErrors.HasApplications;

            db.Internships.Remove(internship);
            await db.SaveChangesAsync(ct);
            return Result.Deleted;
        }

        public async Task<ErrorOr<Updated>> CloseAsync(int id, CancellationToken ct)
        {
            var companyId = currentUser.RequireUserId(Roles.Company);
            if (companyId.IsError) return companyId.Errors;

            var internship = await FindOwnedAsync(id, companyId.Value, ct);
            if (internship is null) return InternshipErrors.NotFound;

            if (internship.Status is not (InternshipStatus.Approved or InternshipStatus.Full))
                return InternshipErrors.CannotClose;

            internship.Status = InternshipStatus.Closed;
            await db.SaveChangesAsync(ct);
            return Result.Updated;
        }

        public async Task<ErrorOr<Updated>> ReopenAsync(int id, CancellationToken ct)
        {
            var companyId = currentUser.RequireUserId(Roles.Company);
            if (companyId.IsError) return companyId.Errors;

            var internship = await FindOwnedAsync(id, companyId.Value, ct);
            if (internship is null) return InternshipErrors.NotFound;

            if (internship.Status != InternshipStatus.Closed)
                return InternshipErrors.NotClosed;

            var accepted = await CountAcceptedAsync(id, ct);
            internship.Status = accepted >= internship.MaxApplicants ? InternshipStatus.Full : InternshipStatus.Approved;

            await db.SaveChangesAsync(ct);
            return Result.Updated;
        }

        // ---------- Helpers ----------

        // Tracked, because callers modify the entity. Scoping by owner is what stops a company
        // from touching another company's internship.
        private Task<Internship?> FindOwnedAsync(int id, int companyId, CancellationToken ct) =>
            db.Internships.FirstOrDefaultAsync(i => i.Id == id && i.ProviderId == companyId, ct);

        private Task<int> CountAcceptedAsync(int internshipId, CancellationToken ct) =>
            db.Applications.CountAsync(a => a.InternshipId == internshipId
                                            && a.Status == ApplicationStatus.Approved, ct);

        // The validator already ran, so every Match(...) below succeeds.
        private static void Apply(Internship internship, SaveInternshipRequest request)
        {
            var title = request.Title.Trim();
            var slug = title.ToSlug();

            internship.Title = title;
            internship.Slug = slug.Length == 0 ? null : slug;
            internship.TrainingNature = request.TrainingNature.TrimToNull();
            internship.Location = Lookups.Match(Lookups.Cities, request.Location)!;
            internship.WorkType = Lookups.Match(Lookups.WorkTypes, request.WorkType)!;
            internship.Category = request.Category.TrimToNull();
            internship.TargetMajor = Lookups.Match(Lookups.Majors, request.TargetMajor)!;
            internship.MaxApplicants = request.MaxApplicants;
            internship.ApplicationDeadline = request.ApplicationDeadline;
        }
    }
}
