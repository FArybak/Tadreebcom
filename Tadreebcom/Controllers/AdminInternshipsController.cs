namespace Tadreebcom.Controllers
{
    [Route("api/admin/internships")]
    public sealed class AdminInternshipsController(IAdminInternshipService internships) : AdminApiController
    {
        [HttpGet]
        [ProducesResponseType<PagedResult<AdminInternshipDto>>(Status200OK)]
        public async Task<IActionResult> Search([FromQuery] AdminInternshipsRequest request, CancellationToken ct) =>
            Respond(await internships.SearchAsync(request, ct));

        [HttpGet("export")]
        [ProducesResponseType<FileContentResult>(Status200OK, CsvFile.ContentType)]
        public async Task<IActionResult> Export([FromQuery] AdminInternshipsRequest request, CancellationToken ct) =>
            RespondFile(await internships.ExportAsync(request, ct));

        [HttpPut("{id:int}/status")]
        [ProducesResponseType(Status204NoContent)]
        public async Task<IActionResult> SetStatus(int id, SetInternshipStatusRequest request, CancellationToken ct) =>
            RespondNoContent(await internships.SetStatusAsync(id, request, ct));
    }
}