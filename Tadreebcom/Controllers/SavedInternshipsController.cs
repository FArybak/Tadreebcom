namespace Tadreebcom.Controllers
{
    [Route("api/saved-internships")]
    [Authorize(Roles = Roles.Student)]
    public sealed class SavedInternshipsController(ISavedInternshipService saved) : ApiController
    {
        [HttpGet]
        [ProducesResponseType<PagedResult<SavedInternshipDto>>(Status200OK)]
        public async Task<IActionResult> List([FromQuery] PageRequest request, CancellationToken ct) =>
            Respond(await saved.ListMineAsync(request, ct));

        [HttpGet("count")]
        [ProducesResponseType<int>(Status200OK)]
        public async Task<IActionResult> Count(CancellationToken ct) =>
            Respond(await saved.GetMyCountAsync(ct));

        // Idempotent: saving twice is not an error.
        [HttpPut("{internshipId:int}")]
        [ProducesResponseType(Status204NoContent)]
        public async Task<IActionResult> Save(int internshipId, CancellationToken ct) =>
            RespondNoContent(await saved.SaveAsync(internshipId, ct));

        [HttpDelete("{internshipId:int}")]
        [ProducesResponseType(Status204NoContent)]
        public async Task<IActionResult> Unsave(int internshipId, CancellationToken ct) =>
            RespondNoContent(await saved.UnsaveAsync(internshipId, ct));
    }
}