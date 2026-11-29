using Application.Common.Models;
using Application.Features.Admin;
using ErrorOr;

namespace Application.Interfaces
{
    public interface IAdminInternshipService
    {
        Task<ErrorOr<PagedResult<AdminInternshipDto>>> SearchAsync(AdminInternshipsRequest request, CancellationToken ct);
        Task<ErrorOr<Updated>> SetStatusAsync(int internshipId, SetInternshipStatusRequest request, CancellationToken ct);
        Task<ErrorOr<CsvFile>> ExportAsync(AdminInternshipsRequest request, CancellationToken ct);   // paging is ignored
    }
}
