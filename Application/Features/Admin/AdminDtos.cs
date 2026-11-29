using Application.Common.Constants;
using Application.Features.Applications;
using Domain.Enums;

namespace Application.Features.Admin
{
    // ---------- Companies ----------
    public sealed record AdminCompaniesRequest(
        ProviderStatus? Status = null, string? Keyword = null,
        int Page = 1, int PageSize = PagingDefaults.DefaultPageSize);

    public sealed record SetCompanyStatusRequest(ProviderStatus Status);

    public sealed record AdminCompanyCountsDto(int Pending, int Approved, int Rejected);

    public sealed record AdminCompanyDto(
        int Id, string Name, string Email, string? PhoneNumber, string? Website,
        string Industry, string? City, string? Description,
        ProviderStatus Status, DateTime CreatedAtUtc, int InternshipCount);

    // ---------- Internships ----------
    public sealed record AdminInternshipsRequest(
        InternshipStatus? Status = null, int? CompanyId = null, string? Keyword = null,
        int Page = 1, int PageSize = PagingDefaults.DefaultPageSize);

    public sealed record SetInternshipStatusRequest(InternshipStatus Status);

    public sealed record AdminInternshipDto(
        int Id, string Title, int CompanyId, string CompanyName, string TargetMajor,
        string? Location, string? WorkType, InternshipStatus Status,
        int MaxApplicants, int ApplicantCount, int AcceptedCount,
        DateOnly? ApplicationDeadline, DateTime CreatedAtUtc);

    // ---------- Dashboard ----------
    public sealed record AdminInternshipCountsDto(
        int Total, int Open, int Pending, int Approved, int Full, int Closed, int Rejected);

    public sealed record MajorDemandDto(string Major, int Internships, int Applications);

    public sealed record AdminDashboardDto(
        int Students,
        AdminCompanyCountsDto Companies,
        AdminInternshipCountsDto Internships,
        ApplicationStatsDto Applications,
        IReadOnlyList<MajorDemandDto> TopMajors);

    // ---------- Students ----------
    public sealed record AdminStudentsRequest(
        string? Keyword = null, string? Major = null,
        int Page = 1, int PageSize = PagingDefaults.DefaultPageSize);

    public sealed record AdminStudentDto(
        int Id, string Username, string FullName, string Email, string? PhoneNumber,
        string? University, string? Major, DateTime CreatedAtUtc,
        int ApplicationCount, int AcceptedCount);

    // ---------- Applications ----------
    public sealed record AdminApplicationsRequest(
        ApplicationStatus? Status = null, int? CompanyId = null, int? InternshipId = null,
        int? StudentId = null, string? Keyword = null, DateOnly? From = null, DateOnly? To = null,
        int Page = 1, int PageSize = PagingDefaults.DefaultPageSize);

    public sealed record AdminApplicationDto(
        int ApplicationId, int StudentId, string StudentName, string StudentEmail,
        int InternshipId, string InternshipTitle, int CompanyId, string CompanyName,
        ApplicationStatus Status, DateTime AppliedAtUtc, DateTime? DecidedAtUtc);
}