using Application.Common.Models;
using Application.Features.SavedInternships;
using ErrorOr;

namespace Application.Interfaces
{
    public interface ISavedInternshipService
    {
        Task<ErrorOr<Success>> SaveAsync(int internshipId, CancellationToken ct);
        Task<ErrorOr<Deleted>> UnsaveAsync(int internshipId, CancellationToken ct);
        Task<ErrorOr<PagedResult<SavedInternshipDto>>> ListMineAsync(PageRequest request, CancellationToken ct);
        Task<ErrorOr<int>> GetMyCountAsync(CancellationToken ct);
    }
}
