using Application.Common;
using Application.Common.Constants;
using Application.Common.Csv;
using Application.Common.Models;
using Application.Features.Admin;
using Application.Interfaces;
using Domain.Entities;
using ErrorOr;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;


namespace Application.Services
{
    public sealed class AdminApplicationService(
       IApplicationDbContext db,
       ICurrentUser currentUser,
       TimeProvider timeProvider,
       IValidator<AdminApplicationsRequest> validator) : IAdminApplicationService
    {
        private static readonly Expression<Func<InternshipApplication, AdminApplicationDto>> ToDto =
            a => new AdminApplicationDto(
                a.Id, a.StudentId, a.Student.FirstName + " " + a.Student.LastName, a.Student.Email,
                a.InternshipId, a.Internship.Title, a.Internship.ProviderId, a.Internship.Provider.ProviderName,
                a.Status, a.CreatedAtUtc, a.UpdatedAtUtc);   // an application only changes when it is decided

        public async Task<ErrorOr<PagedResult<AdminApplicationDto>>> SearchAsync(
            AdminApplicationsRequest request, CancellationToken ct)
        {
            var admin = currentUser.RequireAdmin();
            if (admin.IsError) return admin.Errors;

            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid) return validation.ToErrors();

            var query = Filter(request);
            var total = await query.CountAsync(ct);

            var items = await Ordered(query)
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(ToDto)
                .ToListAsync(ct);

            return new PagedResult<AdminApplicationDto>(items, request.Page, request.PageSize, total);
        }

        public async Task<ErrorOr<CsvFile>> ExportAsync(AdminApplicationsRequest request, CancellationToken ct)
        {
            var admin = currentUser.RequireAdmin();
            if (admin.IsError) return admin.Errors;

            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid) return validation.ToErrors();

            var rows = await Ordered(Filter(request)).Select(ToDto).ToExportListAsync(ct);
            if (rows.IsError) return rows.Errors;

            var csv = new CsvBuilder("Application ID", "Student", "Student email", "Internship", "Company",
                "Status", "Applied (Jordan time)", "Decided (Jordan time)");

            foreach (var a in rows.Value)
                csv.AddRow(a.ApplicationId, a.StudentName, a.StudentEmail, a.InternshipTitle, a.CompanyName,
                    a.Status, a.AppliedAtUtc.ToJordanTime(), a.DecidedAtUtc?.ToJordanTime());

            return new CsvFile($"applications-{timeProvider.Today():yyyy-MM-dd}.csv", csv.ToBytes());
        }

        private IQueryable<InternshipApplication> Filter(AdminApplicationsRequest request)
        {
            var query = db.Applications.AsNoTracking();

            if (request.Status.HasValue)
                query = query.Where(a => a.Status == request.Status.Value);

            if (request.CompanyId.HasValue)
                query = query.Where(a => a.Internship.ProviderId == request.CompanyId.Value);

            if (request.InternshipId.HasValue)
                query = query.Where(a => a.InternshipId == request.InternshipId.Value);

            if (request.StudentId.HasValue)
                query = query.Where(a => a.StudentId == request.StudentId.Value);

            if (!string.IsNullOrWhiteSpace(request.Keyword))
            {
                var keyword = request.Keyword.Trim();
                query = query.Where(a => a.Internship.Title.Contains(keyword)
                                         || a.Internship.Provider.ProviderName.Contains(keyword)
                                         || a.Student.Email.Contains(keyword)
                                         || (a.Student.FirstName + " " + a.Student.LastName).Contains(keyword));
            }

            // Both dates are Jordan calendar days and inclusive.
            if (request.From is { } fromDate)
            {
                var start = fromDate.StartOfDayUtc();
                query = query.Where(a => a.CreatedAtUtc >= start);
            }

            if (request.To is { } toDate)
            {
                var endExclusive = toDate.AddDays(1).StartOfDayUtc();
                query = query.Where(a => a.CreatedAtUtc < endExclusive);
            }

            return query;
        }

        private static IOrderedQueryable<InternshipApplication> Ordered(IQueryable<InternshipApplication> query) =>
            query.OrderByDescending(a => a.CreatedAtUtc).ThenByDescending(a => a.Id);
    }
}
