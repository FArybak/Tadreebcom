using Application.Features.Students;
using ErrorOr;

namespace Application.Interfaces
{
    public interface IStudentService
    {
        Task<ErrorOr<StudentProfileDto>> GetProfileAsync(CancellationToken ct);
        Task<ErrorOr<Updated>> UpdateProfileAsync(UpdateStudentProfileRequest request, CancellationToken ct);
    }
}
