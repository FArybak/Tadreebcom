using Application.Common.Models;
using Application.Features.Admin;
using ErrorOr;

namespace Application.Interfaces
{
    public interface IAdminApplicationService
    {
        Task<ErrorOr<PagedResult<AdminApplicationDto>>> SearchAsync(AdminApplicationsRequest request, CancellationToken ct);
        Task<ErrorOr<CsvFile>> ExportAsync(AdminApplicationsRequest request, CancellationToken ct);   // paging is ignored
    }
}
