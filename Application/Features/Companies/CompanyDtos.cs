using Application.Common.Constants;
using Domain.Enums;

namespace Application.Features.Companies
{
    public sealed record CompanyProfileDto(
        string CompanyName, string Email, string? PhoneNumber, string? Website,
        string Industry, string? City, string? Description, ProviderStatus Status);

    public sealed record UpdateCompanyProfileRequest(
        string CompanyName, string? PhoneNumber, string? Website,
        string Industry, string City, string? Description);

    public sealed record CompanySearchRequest(
    string? Keyword, string? City, string? Industry,
    int Page = 1, int PageSize = PagingDefaults.DefaultPageSize);

    public sealed record CompanyListItemDto(
        int Id, string Name, string Industry, string? City, string? Website, int OpenInternships);

    public sealed record CompanyPublicDto(
        int Id, string Name, string Industry, string? City, string? Website,
        string? Description, int OpenInternships, string? ContactEmail);
}
