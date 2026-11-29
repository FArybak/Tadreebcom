using Application.Common;
using Application.Common.Constants;
using Application.Common.Csv;
using Application.Common.Models;
using Application.Features.Admin;
using Application.Features.Companies;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using ErrorOr;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Application.Services
{
    public sealed class AdminCompanyService(
        IApplicationDbContext db,
        ICurrentUser currentUser,
        TimeProvider timeProvider,
        IValidator<AdminCompaniesRequest> searchValidator,
        IValidator<SetCompanyStatusRequest> statusValidator) : IAdminCompanyService
    {
        public async Task<ErrorOr<PagedResult<AdminCompanyDto>>> SearchAsync(
            AdminCompaniesRequest request, CancellationToken ct)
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

            return new PagedResult<AdminCompanyDto>(items, request.Page, request.PageSize, total);
        }

        public async Task<ErrorOr<CsvFile>> ExportAsync(AdminCompaniesRequest request, CancellationToken ct)
        {
            var admin = currentUser.RequireAdmin();
            if (admin.IsError) return admin.Errors;

            var validation = await searchValidator.ValidateAsync(request, ct);
            if (!validation.IsValid) return validation.ToErrors();

            var rows = await Ordered(Filter(request), request).Select(ToDto).ToExportListAsync(ct);
            if (rows.IsError) return rows.Errors;

            var csv = new CsvBuilder("Company ID", "Name", "Email", "Phone", "Website", "Industry", "City",
                "Status", "Registered (Jordan time)", "Internships");

            foreach (var c in rows.Value)
                csv.AddRow(c.Id, c.Name, c.Email, c.PhoneNumber, c.Website, c.Industry, c.City,
                    c.Status, c.CreatedAtUtc.ToJordanTime(), c.InternshipCount);

            return new CsvFile($"companies-{timeProvider.Today():yyyy-MM-dd}.csv", csv.ToBytes());
        }

        // Feeds the "Pending (2) / Approved (23) / Rejected (6)" tabs from your admin screen.
        public async Task<ErrorOr<AdminCompanyCountsDto>> GetCountsAsync(CancellationToken ct)
        {
            var admin = currentUser.RequireAdmin();
            if (admin.IsError) return admin.Errors;

            var counts = await db.TrainingProviders.AsNoTracking()
                .GroupBy(p => p.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToListAsync(ct);

            int Of(ProviderStatus status) => counts.FirstOrDefault(c => c.Status == status)?.Count ?? 0;

            return new AdminCompanyCountsDto(
                Of(ProviderStatus.Pending), Of(ProviderStatus.Approved), Of(ProviderStatus.Rejected));
        }

        public async Task<ErrorOr<Updated>> SetStatusAsync(
            int companyId, SetCompanyStatusRequest request, CancellationToken ct)
        {
            var admin = currentUser.RequireAdmin();
            if (admin.IsError) return admin.Errors;

            var validation = await statusValidator.ValidateAsync(request, ct);
            if (!validation.IsValid) return validation.ToErrors();

            var company = await db.TrainingProviders.FirstOrDefaultAsync(p => p.Id == companyId, ct);
            if (company is null) return CompanyErrors.NotFound;

            // Idempotent: setting the current status again changes nothing.
            if (company.Status == request.Status) return Result.Updated;

            company.Status = request.Status;
            await db.SaveChangesAsync(ct);

            // Nothing else to update: public queries filter on the company status, and login
            // already refuses rejected and pending companies.
            return Result.Updated;
        }

        public async Task<ErrorOr<Deleted>> DeleteAsync(int companyId, CancellationToken ct)
        {
            var admin = currentUser.RequireAdmin();
            if (admin.IsError) return admin.Errors;

            // One statement; the database cascades to the company's internships, and from there
            // to their applications and saved items.
            var deleted = await db.TrainingProviders
                .Where(p => p.Id == companyId)
                .ExecuteDeleteAsync(ct);

            return deleted > 0 ? Result.Deleted : CompanyErrors.NotFound;
        }

        private static readonly Expression<Func<TrainingProvider, AdminCompanyDto>> ToDto = p => new AdminCompanyDto(
           p.Id, p.ProviderName, p.ContactEmail, p.PhoneNumber, p.Website,
           p.ProviderType, p.Location, p.Description, p.Status, p.CreatedAtUtc,
           p.Internships.Count());

        private IQueryable<TrainingProvider> Filter(AdminCompaniesRequest request)
        {
            var query = db.TrainingProviders.AsNoTracking();

            if (request.Status.HasValue)
                query = query.Where(p => p.Status == request.Status.Value);

            if (!string.IsNullOrWhiteSpace(request.Keyword))
            {
                var keyword = request.Keyword.Trim();
                query = query.Where(p => p.ProviderName.Contains(keyword)
                                         || p.ContactEmail.Contains(keyword));
            }

            return query;
        }

        // The approval queue is first come, first served; everything else shows newest first.
        private static IOrderedQueryable<TrainingProvider> Ordered(
            IQueryable<TrainingProvider> query, AdminCompaniesRequest request) =>
            request.Status == ProviderStatus.Pending
                ? query.OrderBy(p => p.CreatedAtUtc).ThenBy(p => p.Id)
                : query.OrderByDescending(p => p.CreatedAtUtc).ThenByDescending(p => p.Id);
    }
}
