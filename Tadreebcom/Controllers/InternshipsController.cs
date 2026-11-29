namespace Tadreebcom.Controllers
{
    [Route("api/internships")]
    public sealed class InternshipsController(IInternshipService internships) : ApiController
    {
        // ---------- Public ----------

        [HttpGet, AllowAnonymous]
        [ProducesResponseType<PagedResult<InternshipListItemDto>>(Status200OK)]
        public async Task<IActionResult> Search([FromQuery] InternshipSearchRequest request, CancellationToken ct) =>
            Respond(await internships.SearchAsync(request, ct));

        // Anonymous, but the token is still read: the owner and the admin see internships others cannot.
        [HttpGet("{id:int}"), AllowAnonymous]
        [ProducesResponseType<InternshipDetailsDto>(Status200OK)]
        public async Task<IActionResult> GetById(int id, CancellationToken ct) =>
            Respond(await internships.GetByIdAsync(id, ct));

        // ---------- Company ----------

        [HttpGet("mine"), Authorize(Roles = Roles.Company)]
        [ProducesResponseType<PagedResult<CompanyInternshipDto>>(Status200OK)]
        public async Task<IActionResult> ListMine([FromQuery] PageRequest request, CancellationToken ct) =>
            Respond(await internships.ListMineAsync(request, ct));

        [HttpPost, Authorize(Roles = Roles.Company)]
        [ProducesResponseType<IdResponse>(Status201Created)]
        public async Task<IActionResult> Create(SaveInternshipRequest request, CancellationToken ct) =>
            Respond(await internships.CreateAsync(request, ct),
                id => CreatedAtAction(nameof(GetById), new { id }, new IdResponse(id)));

        [HttpPut("{id:int}"), Authorize(Roles = Roles.Company)]
        [ProducesResponseType(Status204NoContent)]
        public async Task<IActionResult> Update(int id, SaveInternshipRequest request, CancellationToken ct) =>
            RespondNoContent(await internships.UpdateAsync(id, request, ct));

        [HttpDelete("{id:int}"), Authorize(Roles = Roles.Company)]
        [ProducesResponseType(Status204NoContent)]
        public async Task<IActionResult> Delete(int id, CancellationToken ct) =>
            RespondNoContent(await internships.DeleteAsync(id, ct));

        [HttpPost("{id:int}/close"), Authorize(Roles = Roles.Company)]
        [ProducesResponseType(Status204NoContent)]
        public async Task<IActionResult> Close(int id, CancellationToken ct) =>
            RespondNoContent(await internships.CloseAsync(id, ct));

        [HttpPost("{id:int}/reopen"), Authorize(Roles = Roles.Company)]
        [ProducesResponseType(Status204NoContent)]
        public async Task<IActionResult> Reopen(int id, CancellationToken ct) =>
            RespondNoContent(await internships.ReopenAsync(id, ct));
    }
}