using Application.Common.Constants;
using Domain.Enums;

namespace Application.Features.Applications
{
    public sealed record SetApplicationStatusRequest(ApplicationStatus Status);

    public sealed record ApplicantsRequest(
        ApplicationStatus? Status = null,
        int Page = 1,
        int PageSize = PagingDefaults.DefaultPageSize);

    public sealed record StudentApplicationDto(
        int ApplicationId, int InternshipId, string InternshipTitle, string CompanyName,
        ApplicationStatus Status, DateTime AppliedAtUtc, DateTime? DecidedAtUtc);

    public sealed record ApplicationStatsDto(int Total, int Pending, int Approved, int Rejected);

    public sealed record ApplicantDto(
        int ApplicationId, int StudentId, string FullName, string Email, string? PhoneNumber,
        string? University, string? Major, ApplicationStatus Status, DateTime AppliedAtUtc);

}
