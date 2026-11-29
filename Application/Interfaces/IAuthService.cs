using Application.Features.Auth;
using ErrorOr;

namespace Application.Interfaces
{
    public interface IAuthService
    {
        Task<ErrorOr<Created>> RegisterStudentAsync(RegisterStudentRequest request, CancellationToken ct);
        Task<ErrorOr<Created>> RegisterCompanyAsync(RegisterCompanyRequest request, CancellationToken ct);
        Task<ErrorOr<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken ct);
    }
}
