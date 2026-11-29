using Application.Common.Models;
using Application.Features.Internships;
using ErrorOr;

namespace Application.Interfaces
{
    public interface IInternshipService
    {
        // Public
        Task<ErrorOr<PagedResult<InternshipListItemDto>>> SearchAsync(InternshipSearchRequest request, CancellationToken ct);
        Task<ErrorOr<InternshipDetailsDto>> GetByIdAsync(int id, CancellationToken ct);

        // Company
        Task<ErrorOr<PagedResult<CompanyInternshipDto>>> ListMineAsync(PageRequest request, CancellationToken ct);
        Task<ErrorOr<int>> CreateAsync(SaveInternshipRequest request, CancellationToken ct);
        Task<ErrorOr<Updated>> UpdateAsync(int id, SaveInternshipRequest request, CancellationToken ct);
        Task<ErrorOr<Deleted>> DeleteAsync(int id, CancellationToken ct);
        Task<ErrorOr<Updated>> CloseAsync(int id, CancellationToken ct);
        Task<ErrorOr<Updated>> ReopenAsync(int id, CancellationToken ct);
    }
}
