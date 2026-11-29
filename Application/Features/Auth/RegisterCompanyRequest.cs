namespace Application.Features.Auth
{
    public sealed record RegisterCompanyRequest(
       string CompanyName, string Email, string? PhoneNumber, string Password,
       string City, string Industry, string? Website);
}
