using Application.Common.Models;
using Application.Features.Admin;
using ErrorOr;

namespace Application.Interfaces
{
    public interface IAdminCompanyService
    {
        Task<ErrorOr<PagedResult<AdminCompanyDto>>> SearchAsync(AdminCompaniesRequest request, CancellationToken ct);
        Task<ErrorOr<AdminCompanyCountsDto>> GetCountsAsync(CancellationToken ct);
        Task<ErrorOr<Updated>> SetStatusAsync(int companyId, SetCompanyStatusRequest request, CancellationToken ct);
        Task<ErrorOr<Deleted>> DeleteAsync(int companyId, CancellationToken ct);
        Task<ErrorOr<CsvFile>> ExportAsync(AdminCompaniesRequest request, CancellationToken ct);   // paging is ignored
    }
}
