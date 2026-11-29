using Application.Features.Applications;

namespace Application.Features.Students
{
    public sealed record StudentDashboardDto(ApplicationStatsDto Applications, int SavedCount);
}