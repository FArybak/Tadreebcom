using Application.Features.Admin;
using ErrorOr;

namespace Application.Interfaces
{
    public interface IAdminDashboardService
    {
        Task<ErrorOr<AdminDashboardDto>> GetAsync(CancellationToken ct);
    }
}
