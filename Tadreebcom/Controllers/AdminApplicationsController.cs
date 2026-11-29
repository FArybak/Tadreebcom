namespace Tadreebcom.Controllers
{
    [Route("api/admin/applications")]
    public sealed class AdminApplicationsController(IAdminApplicationService applications) : AdminApiController
    {
        [HttpGet]
        [ProducesResponseType<PagedResult<AdminApplicationDto>>(Status200OK)]
        public async Task<IActionResult> Search([FromQuery] AdminApplicationsRequest request, CancellationToken ct) =>
            Respond(await applications.SearchAsync(request, ct));

        [HttpGet("export")]
        [ProducesResponseType<FileContentResult>(Status200OK, CsvFile.ContentType)]
        public async Task<IActionResult> Export([FromQuery] AdminApplicationsRequest request, CancellationToken ct) =>
            RespondFile(await applications.ExportAsync(request, ct));
    }
}
