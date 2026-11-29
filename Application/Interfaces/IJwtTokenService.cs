using Application.Common.Models;

namespace Application.Interfaces
{
    public interface IJwtTokenService
    {
        TokenResult Generate(int userId, string email, string role);
    }
}