namespace Application.Common.Models
{
    public sealed record TokenResult(string Token, DateTime ExpiresAtUtc);
}