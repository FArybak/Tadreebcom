using Application.Common;
using Application.Common.Constants;
using Application.Common.Constants.Application.Common.Constants;
using Application.Features.Admin;
using Application.Features.Applications;
using Application.Interfaces;
using Domain.Enums;
using ErrorOr;
using Microsoft.EntityFrameworkCore;


namespace Application.Services
{
    public sealed class AdminDashboardService(
      IApplicationDbContext db,
      ICurrentUser currentUser,
      TimeProvider timeProvider) : IAdminDashboardService
    {
        private const int TopMajorsCount = 6;

        public async Task<ErrorOr<AdminDashboardDto>> GetAsync(CancellationToken ct)
        {
            var admin = currentUser.RequireAdmin();
            if (admin.IsError) return admin.Errors;

            var today = timeProvider.Today();

            var students = await db.Students.AsNoTracking().CountAsync(ct);

            var companies = await db.TrainingProviders.AsNoTracking()
                .GroupBy(p => p.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Status, x => x.Count, ct);

            var internships = await db.Internships.AsNoTracking()
                .GroupBy(i => i.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Status, x => x.Count, ct);

            // "Open" = what a student can apply to right now (same rules as public search plus ApplyAsync).
            var open = await db.Internships.AsNoTracking().CountAsync(i =>
                i.Status == InternshipStatus.Approved
                && i.Provider.Status == ProviderStatus.Approved
                && (i.ApplicationDeadline == null || i.ApplicationDeadline >= today), ct);

            var applications = await db.Applications.AsNoTracking()
                .GroupBy(a => a.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Status, x => x.Count, ct);

            var liveByMajor = await db.Internships.AsNoTracking()
                .Where(i => i.Status == InternshipStatus.Approved || i.Status == InternshipStatus.Full)
                .GroupBy(i => i.TargetMajor)
                .Select(g => new { Major = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Major, x => x.Count, ct);

            var applicationsByMajor = await db.Applications.AsNoTracking()
                .GroupBy(a => a.Internship.TargetMajor)
                .Select(g => new { Major = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Major, x => x.Count, ct);

            // Starting from the fixed list keeps majors with zero internships visible.
            var topMajors = Lookups.Majors
                .Union(liveByMajor.Keys)
                .Union(applicationsByMajor.Keys)
                .Select(major => new MajorDemandDto(
                    major,
                    liveByMajor.GetValueOrDefault(major),
                    applicationsByMajor.GetValueOrDefault(major)))
                .OrderByDescending(m => m.Internships)
                .ThenByDescending(m => m.Applications)
                .ThenBy(m => m.Major, StringComparer.Ordinal)
                .Take(TopMajorsCount)
                .ToList();

            var applicationsPending = applications.GetValueOrDefault(ApplicationStatus.Pending);
            var applicationsApproved = applications.GetValueOrDefault(ApplicationStatus.Approved);
            var applicationsRejected = applications.GetValueOrDefault(ApplicationStatus.Rejected);

            return new AdminDashboardDto(
                students,
                new AdminCompanyCountsDto(
                    companies.GetValueOrDefault(ProviderStatus.Pending),
                    companies.GetValueOrDefault(ProviderStatus.Approved),
                    companies.GetValueOrDefault(ProviderStatus.Rejected)),
                new AdminInternshipCountsDto(
                    internships.Values.Sum(),
                    open,
                    internships.GetValueOrDefault(InternshipStatus.Pending),
                    internships.GetValueOrDefault(InternshipStatus.Approved),
                    internships.GetValueOrDefault(InternshipStatus.Full),
                    internships.GetValueOrDefault(InternshipStatus.Closed),
                    internships.GetValueOrDefault(InternshipStatus.Rejected)),
                new ApplicationStatsDto(
                    applicationsPending + applicationsApproved + applicationsRejected,
                    applicationsPending, applicationsApproved, applicationsRejected),
                topMajors);
        }
    }
}