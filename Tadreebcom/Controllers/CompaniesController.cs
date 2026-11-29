namespace Tadreebcom.Controllers
{
    [Route("api/companies")]
    public sealed class CompaniesController(ICompanyService companies) : ApiController
    {
        // ---------- Public ----------

        [HttpGet, AllowAnonymous]
        [ProducesResponseType<PagedResult<CompanyListItemDto>>(Status200OK)]
        public async Task<IActionResult> Search([FromQuery] CompanySearchRequest request, CancellationToken ct) =>
            Respond(await companies.SearchAsync(request, ct));

        [HttpGet("{id:int}"), AllowAnonymous]
        [ProducesResponseType<CompanyPublicDto>(Status200OK)]
        public async Task<IActionResult> GetPublic(int id, CancellationToken ct) =>
            Respond(await companies.GetPublicAsync(id, ct));

        // ---------- The logged-in company ----------

        [HttpGet("me"), Authorize(Roles = Roles.Company)]
        [ProducesResponseType<CompanyProfileDto>(Status200OK)]
        public async Task<IActionResult> GetProfile(CancellationToken ct) =>
            Respond(await companies.GetProfileAsync(ct));

        [HttpPut("me"), Authorize(Roles = Roles.Company)]
        [ProducesResponseType(Status204NoContent)]
        public async Task<IActionResult> UpdateProfile(UpdateCompanyProfileRequest request, CancellationToken ct) =>
            RespondNoContent(await companies.UpdateProfileAsync(request, ct));
    }
}