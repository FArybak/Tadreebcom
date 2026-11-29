using Application.Interfaces;
using Microsoft.IdentityModel.JsonWebTokens;
using System.Security.Claims;

namespace Tadreebcom.Services
{
    public sealed class CurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
    {
        private ClaimsPrincipal? Principal => httpContextAccessor.HttpContext?.User;

        public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated ?? false;

        public int? UserId
        {
            get
            {
                // "sub" is what JwtTokenService writes; NameIdentifier is what the framework
                // remaps it to if inbound claim mapping is on. Accept both so it can't silently break.
                var value = Principal?.FindFirstValue(JwtRegisteredClaimNames.Sub)
                         ?? Principal?.FindFirstValue(ClaimTypes.NameIdentifier);

                return int.TryParse(value, out var id) ? id : null;
            }
        }

        public string? Role => Principal?.FindFirstValue(ClaimTypes.Role);
    }
}