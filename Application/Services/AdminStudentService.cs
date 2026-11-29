using Application.Common;
using Application.Common.Constants;
using Application.Common.Csv;
using Application.Common.Models;
using Application.Features.Admin;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using ErrorOr;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Application.Services
{
    public sealed class AdminStudentService(
         IApplicationDbContext db,
         ICurrentUser currentUser,
         TimeProvider timeProvider,
         IValidator<AdminStudentsRequest> validator) : IAdminStudentService
    {
        // One projection shared by the screen and the report.
        private static readonly Expression<Func<Student, AdminStudentDto>> ToDto = s => new AdminStudentDto(
            s.Id, s.Username, s.FirstName + " " + s.LastName, s.Email, s.PhoneNumber,
            s.University, s.Major, s.CreatedAtUtc,
            s.Applications.Count(),
            s.Applications.Count(a => a.Status == ApplicationStatus.Approved));

        public async Task<ErrorOr<PagedResult<AdminStudentDto>>> SearchAsync(
            AdminStudentsRequest request, CancellationToken ct)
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

            return new PagedResult<AdminStudentDto>(items, request.Page, request.PageSize, total);
        }

        public async Task<ErrorOr<CsvFile>> ExportAsync(AdminStudentsRequest request, CancellationToken ct)
        {
            var admin = currentUser.RequireAdmin();
            if (admin.IsError) return admin.Errors;

            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid) return validation.ToErrors();

            var rows = await Ordered(Filter(request)).Select(ToDto).ToExportListAsync(ct);
            if (rows.IsError) return rows.Errors;

            var csv = new CsvBuilder("Student ID", "Username", "Full name", "Email", "Phone",
                "University", "Major", "Registered (Jordan time)", "Applications", "Accepted");

            foreach (var s in rows.Value)
                csv.AddRow(s.Id, s.Username, s.FullName, s.Email, s.PhoneNumber,
                    s.University, s.Major, s.CreatedAtUtc.ToJordanTime(), s.ApplicationCount, s.AcceptedCount);

            return new CsvFile($"students-{timeProvider.Today():yyyy-MM-dd}.csv", csv.ToBytes());
        }

        private IQueryable<Student> Filter(AdminStudentsRequest request)
        {
            var query = db.Students.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(request.Keyword))
            {
                var keyword = request.Keyword.Trim();
                query = query.Where(s => s.Username.Contains(keyword)
                                         || s.Email.Contains(keyword)
                                         || (s.FirstName + " " + s.LastName).Contains(keyword));
            }

            if (!string.IsNullOrWhiteSpace(request.Major))
            {
                var major = request.Major.Trim();
                query = query.Where(s => s.Major == major);
            }

            return query;
        }

        private static IOrderedQueryable<Student> Ordered(IQueryable<Student> query) =>
            query.OrderByDescending(s => s.CreatedAtUtc).ThenByDescending(s => s.Id);
    }
}