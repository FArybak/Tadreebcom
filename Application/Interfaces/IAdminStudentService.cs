using Application.Common.Models;
using Application.Features.Admin;
using ErrorOr;

namespace Application.Interfaces
{
    public interface IAdminStudentService
    {
        Task<ErrorOr<PagedResult<AdminStudentDto>>> SearchAsync(AdminStudentsRequest request, CancellationToken ct);
        Task<ErrorOr<CsvFile>> ExportAsync(AdminStudentsRequest request, CancellationToken ct);   // paging is ignored
    }
}
