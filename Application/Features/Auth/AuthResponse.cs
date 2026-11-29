namespace Application.Features.Auth
{
    public sealed record AuthResponse(string Token, DateTime ExpiresAtUtc, string Role, string DisplayName);

}
