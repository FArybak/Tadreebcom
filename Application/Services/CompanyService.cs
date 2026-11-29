using Application.Common;
using Application.Common.Constants;
using Application.Common.Constants.Application.Common.Constants;
using Application.Common.Models;
using Application.Features.Companies;
using Application.Interfaces;
using Domain.Enums;
using ErrorOr;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Application.Services
{
    public sealed class CompanyService(
        IApplicationDbContext db,
        ICurrentUser currentUser,
        TimeProvider timeProvider,
        IValidator<UpdateCompanyProfileRequest> updateValidator,
        IValidator<CompanySearchRequest> searchValidator) : ICompanyService
    {
        public async Task<ErrorOr<CompanyProfileDto>> GetProfileAsync(CancellationToken ct)
        {
            var userId = currentUser.RequireUserId(Roles.Company);
            if (userId.IsError) return userId.Errors;

            var profile = await db.TrainingProviders.AsNoTracking()
                .Where(p => p.Id == userId.Value)
                .Select(p => new CompanyProfileDto(
                    p.ProviderName, p.ContactEmail, p.PhoneNumber, p.Website,
                    p.ProviderType, p.Location, p.Description, p.Status))
                .FirstOrDefaultAsync(ct);

            if (profile is null) return CompanyErrors.NotFound;
            return profile;
        }

        public async Task<ErrorOr<Updated>> UpdateProfileAsync(UpdateCompanyProfileRequest request, CancellationToken ct)
        {
            var userId = currentUser.RequireUserId(Roles.Company);
            if (userId.IsError) return userId.Errors;

            var validation = await updateValidator.ValidateAsync(request, ct);
            if (!validation.IsValid) return validation.ToErrors();

            var company = await db.TrainingProviders.FirstOrDefaultAsync(p => p.Id == userId.Value, ct);
            if (company is null) return CompanyErrors.NotFound;

            company.ProviderName = request.CompanyName.Trim();
            company.PhoneNumber = string.IsNullOrWhiteSpace(request.PhoneNumber) ? null : request.PhoneNumber.Trim();
            company.Website = string.IsNullOrWhiteSpace(request.Website) ? null : request.Website.Trim();
            company.ProviderType = Lookups.Match(Lookups.Industries, request.Industry)!;
            company.Location = Lookups.Match(Lookups.Cities, request.City)!;
            company.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();

            await db.SaveChangesAsync(ct);
            return Result.Updated;
        }

        public async Task<ErrorOr<PagedResult<CompanyListItemDto>>> SearchAsync(CompanySearchRequest request, CancellationToken ct)
        {
            var validation = await searchValidator.ValidateAsync(request, ct);
            if (!validation.IsValid) return validation.ToErrors();

            var today = timeProvider.Today();

            var query = db.TrainingProviders.AsNoTracking()
                .Where(p => p.Status == ProviderStatus.Approved);

            if (!string.IsNullOrWhiteSpace(request.Keyword))
            {
                var keyword = request.Keyword.Trim();
                query = query.Where(p => p.ProviderName.Contains(keyword));
            }

            if (!string.IsNullOrWhiteSpace(request.City))
            {
                var city = request.City.Trim();
                query = query.Where(p => p.Location == city);
            }

            if (!string.IsNullOrWhiteSpace(request.Industry))
            {
                var industry = request.Industry.Trim();
                query = query.Where(p => p.ProviderType == industry);
            }

            var total = await query.CountAsync(ct);

            // Companies with the most open internships first, then alphabetical.
            var items = await query
                .OrderByDescending(p => p.Internships.Count(i =>
                    i.Status == InternshipStatus.Approved
                    && (i.ApplicationDeadline == null || i.ApplicationDeadline >= today)))
                .ThenBy(p => p.ProviderName)
                .ThenBy(p => p.Id)
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(p => new CompanyListItemDto(
                    p.Id, p.ProviderName, p.ProviderType, p.Location, p.Website,
                    p.Internships.Count(i =>
                        i.Status == InternshipStatus.Approved
                        && (i.ApplicationDeadline == null || i.ApplicationDeadline >= today))))
                .ToListAsync(ct);

            return new PagedResult<CompanyListItemDto>(items, request.Page, request.PageSize, total);
        }

        public async Task<ErrorOr<CompanyPublicDto>> GetPublicAsync(int id, CancellationToken ct)
        {
            var today = timeProvider.Today();
            var showContact = currentUser.IsAuthenticated;   // the email is never shown to anonymous visitors

            var dto = await db.TrainingProviders.AsNoTracking()
                .Where(p => p.Id == id && p.Status == ProviderStatus.Approved)
                .Select(p => new CompanyPublicDto(
                    p.Id, p.ProviderName, p.ProviderType, p.Location, p.Website, p.Description,
                    p.Internships.Count(i =>
                        i.Status == InternshipStatus.Approved
                        && (i.ApplicationDeadline == null || i.ApplicationDeadline >= today)),
                    showContact ? p.ContactEmail : null))
                .FirstOrDefaultAsync(ct);

            if (dto is null) return CompanyErrors.NotFound;
            return dto;
        }
    }
}