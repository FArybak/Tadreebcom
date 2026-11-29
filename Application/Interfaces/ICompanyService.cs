using Application.Common.Models;
using Application.Features.Companies;
using ErrorOr;

namespace Application.Interfaces
{
    public interface ICompanyService
    {
        Task<ErrorOr<CompanyProfileDto>> GetProfileAsync(CancellationToken ct);
        Task<ErrorOr<Updated>> UpdateProfileAsync(UpdateCompanyProfileRequest request, CancellationToken ct);
        Task<ErrorOr<PagedResult<CompanyListItemDto>>> SearchAsync(CompanySearchRequest request, CancellationToken ct);
        Task<ErrorOr<CompanyPublicDto>> GetPublicAsync(int id, CancellationToken ct);
    }
}
