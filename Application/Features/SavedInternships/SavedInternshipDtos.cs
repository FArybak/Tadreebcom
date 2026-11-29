using Domain.Enums;

namespace Application.Features.SavedInternships
{
    public sealed record SavedInternshipDto(
        int InternshipId, string Title, int CompanyId, string CompanyName,
        string? Location, string? WorkType, string TargetMajor,
        InternshipStatus Status, DateOnly? ApplicationDeadline, bool IsExpired,
        DateTime SavedAtUtc);
}