using Application.Common;
using Application.Common.Constants;
using Application.Common.Csv;
using Application.Common.Models;
using Application.Features.Admin;
using Application.Features.Internships;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using ErrorOr;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Application.Services
{
    public sealed class AdminInternshipService(
       IApplicationDbContext db,
       ICurrentUser currentUser,
       TimeProvider timeProvider,
       IValidator<AdminInternshipsRequest> searchValidator,
       IValidator<SetInternshipStatusRequest> statusValidator) : IAdminInternshipService
    {
        public async Task<ErrorOr<PagedResult<AdminInternshipDto>>> SearchAsync(
            AdminInternshipsRequest request, CancellationToken ct)
        {
            var admin = currentUser.RequireAdmin();
            if (admin.IsError) return admin.Errors;

            var validation = await searchValidator.ValidateAsync(request, ct);
            if (!validation.IsValid) return validation.ToErrors();

            var query = Filter(request);
            var total = await query.CountAsync(ct);

            var items = await Ordered(query, request)
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(ToDto)
                .ToListAsync(ct);

            return new PagedResult<AdminInternshipDto>(items, request.Page, request.PageSize, total);
        }

        public async Task<ErrorOr<CsvFile>> ExportAsync(AdminInternshipsRequest request, CancellationToken ct)
        {
            var admin = currentUser.RequireAdmin();
            if (admin.IsError) return admin.Errors;

            var validation = await searchValidator.ValidateAsync(request, ct);
            if (!validation.IsValid) return validation.ToErrors();

            var rows = await Ordered(Filter(request), request).Select(ToDto).ToExportListAsync(ct);
            if (rows.IsError) return rows.Errors;

            var csv = new CsvBuilder("Internship ID", "Title", "Company", "Target major", "City", "Work type",
                "Status", "Max applicants", "Applicants", "Accepted", "Deadline", "Created (Jordan time)");

            foreach (var i in rows.Value)
                csv.AddRow(i.Id, i.Title, i.CompanyName, i.TargetMajor, i.Location, i.WorkType,
                    i.Status, i.MaxApplicants, i.ApplicantCount, i.AcceptedCount,
                    i.ApplicationDeadline, i.CreatedAtUtc.ToJordanTime());

            return new CsvFile($"internships-{timeProvider.Today():yyyy-MM-dd}.csv", csv.ToBytes());
        }

        public async Task<ErrorOr<Updated>> SetStatusAsync(
            int internshipId, SetInternshipStatusRequest request, CancellationToken ct)
        {
            var admin = currentUser.RequireAdmin();
            if (admin.IsError) return admin.Errors;

            var validation = await statusValidator.ValidateAsync(request, ct);
            if (!validation.IsValid) return validation.ToErrors();

            var internship = await db.Internships.FirstOrDefaultAsync(i => i.Id == internshipId, ct);
            if (internship is null) return InternshipErrors.NotFound;

            if (request.Status == InternshipStatus.Rejected)
            {
                // Takedown: allowed from any state. Applications stay in the database.
                if (internship.Status == InternshipStatus.Rejected) return Result.Updated;
                internship.Status = InternshipStatus.Rejected;
            }
            else
            {
                switch (internship.Status)
                {
                    case InternshipStatus.Pending:
                    case InternshipStatus.Rejected:
                        var accepted = await db.Applications.CountAsync(
                            a => a.InternshipId == internshipId && a.Status == ApplicationStatus.Approved, ct);

                        internship.Status = accepted >= internship.MaxApplicants
                            ? InternshipStatus.Full
                            : InternshipStatus.Approved;
                        break;

                    case InternshipStatus.Approved:
                    case InternshipStatus.Full:
                        return Result.Updated;                         // already approved

                    default:                                           // Closed
                        return AdminErrors.InternshipClosedByCompany;  // the company's decision to reverse
                }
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

        private static readonly Expression<Func<Internship, AdminInternshipDto>> ToDto = i => new AdminInternshipDto(
           i.Id, i.Title, i.ProviderId, i.Provider.ProviderName, i.TargetMajor,
           i.Location, i.WorkType, i.Status, i.MaxApplicants,
           i.Applications.Count(),
           i.Applications.Count(a => a.Status == ApplicationStatus.Approved),
           i.ApplicationDeadline, i.CreatedAtUtc);

        private IQueryable<Internship> Filter(AdminInternshipsRequest request)
        {
            var query = db.Internships.AsNoTracking();

            if (request.Status.HasValue)
                query = query.Where(i => i.Status == request.Status.Value);

            if (request.CompanyId.HasValue)
                query = query.Where(i => i.ProviderId == request.CompanyId.Value);

            if (!string.IsNullOrWhiteSpace(request.Keyword))
            {
                var keyword = request.Keyword.Trim();
                query = query.Where(i => i.Title.Contains(keyword)
                                         || i.Provider.ProviderName.Contains(keyword));
            }

            return query;
        }

        private static IOrderedQueryable<Internship> Ordered(
            IQueryable<Internship> query, AdminInternshipsRequest request) =>
            request.Status == InternshipStatus.Pending
                ? query.OrderBy(i => i.CreatedAtUtc).ThenBy(i => i.Id)
                : query.OrderByDescending(i => i.CreatedAtUtc).ThenByDescending(i => i.Id);
    }
}
