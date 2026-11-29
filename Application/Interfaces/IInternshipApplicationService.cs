using Application.Common.Models;
using Application.Features.Applications;
using ErrorOr;

namespace Application.Interfaces
{
    public interface IInternshipApplicationService
    {
        // Student
        Task<ErrorOr<Created>> ApplyAsync(int internshipId, CancellationToken ct);
        Task<ErrorOr<PagedResult<StudentApplicationDto>>> ListMineAsync(PageRequest request, CancellationToken ct);
        Task<ErrorOr<ApplicationStatsDto>> GetMyStatsAsync(CancellationToken ct);
        Task<ErrorOr<Deleted>> WithdrawAsync(int applicationId, CancellationToken ct);

        // Company
        Task<ErrorOr<PagedResult<ApplicantDto>>> ListApplicantsAsync(int internshipId, ApplicantsRequest request, CancellationToken ct);
        Task<ErrorOr<Updated>> SetStatusAsync(int applicationId, SetApplicationStatusRequest request, CancellationToken ct);
    }
}
