using Application.Common.Constants;
using Domain.Enums;

namespace Application.Features.Internships
{
    public sealed record InternshipSearchRequest(
       string? Keyword, string? Major, string? City, string? WorkType,
       int Page = 1, int PageSize = PagingDefaults.DefaultPageSize);

    public sealed record SaveInternshipRequest(
        string Title, string? TrainingNature, string Location, string WorkType,
        string? Category, string TargetMajor, int MaxApplicants,
        DateOnly? ApplicationDeadline = null);

    public sealed record InternshipListItemDto(
        int Id, string Title, int CompanyId, string CompanyName,
        string? Location, string? WorkType, string? Category, string TargetMajor,
        string? Summary, int MaxApplicants, int AcceptedCount,
        InternshipStatus Status, DateTime CreatedAtUtc, DateOnly? ApplicationDeadline,
        bool IsSaved, bool HasApplied);

    public sealed record InternshipDetailsDto(
        int Id, string Title, string? TrainingNature, string? Location, string? WorkType,
        string? Category, string TargetMajor, int MaxApplicants, int AcceptedCount,
        InternshipStatus Status, DateTime CreatedAtUtc,
        int CompanyId, string CompanyName, string CompanyIndustry, string? CompanyWebsite,
        DateOnly? ApplicationDeadline, bool IsExpired,
        bool IsSaved, bool HasApplied);

    public sealed record CompanyInternshipDto(
        int Id, string Title, string TargetMajor, string? Location, string? WorkType,
        InternshipStatus Status, int MaxApplicants, int ApplicantCount, int AcceptedCount,
        DateTime CreatedAtUtc, DateOnly? ApplicationDeadline);
}
