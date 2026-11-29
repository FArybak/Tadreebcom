using Application.Features.Account;
using ErrorOr;

namespace Application.Interfaces
{
    public interface IAccountService
    {
        Task<ErrorOr<Updated>> ChangePasswordAsync(ChangePasswordRequest request, CancellationToken ct);
        Task<ErrorOr<Deleted>> DeleteAccountAsync(DeleteAccountRequest request, CancellationToken ct);
    }
}
