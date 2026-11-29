using Application.Common.Models;
using Application.Interfaces;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

namespace Infrastructure.Authentication
{
    public class JwtTokenService(IOptions<JwtSettings> options, TimeProvider timeProvider) : IJwtTokenService
    {
        private readonly JwtSettings _settings = options.Value;

        public TokenResult Generate(int userId, string email, string role)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Key));
            var now = timeProvider.GetUtcNow().UtcDateTime;
            var expires = now.AddMinutes(_settings.ExpiryMinutes);

            var descriptor = new SecurityTokenDescriptor
            {
                Issuer = _settings.Issuer,
                Audience = _settings.Audience,
                IssuedAt = now,
                Expires = expires,
                SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256),
                Claims = new Dictionary<string, object>
                {
                    [JwtRegisteredClaimNames.Sub] = userId.ToString(), //This code trears the userId as the subject of the token to uniquely identify the user.
                    [JwtRegisteredClaimNames.Email] = email,
                    [ClaimTypes.Role] = role
                }
            };

            return new TokenResult(new JsonWebTokenHandler().CreateToken(descriptor), expires);
        }
    }
}