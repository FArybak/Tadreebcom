namespace Tadreebcom.Controllers
{
    [Route("api/admin/students")]
    public sealed class AdminStudentsController(IAdminStudentService students) : AdminApiController
    {
        [HttpGet]
        [ProducesResponseType<PagedResult<AdminStudentDto>>(Status200OK)]
        public async Task<IActionResult> Search([FromQuery] AdminStudentsRequest request, CancellationToken ct) =>
            Respond(await students.SearchAsync(request, ct));

        [HttpGet("export")]
        [ProducesResponseType<FileContentResult>(Status200OK, CsvFile.ContentType)]
        public async Task<IActionResult> Export([FromQuery] AdminStudentsRequest request, CancellationToken ct) =>
            RespondFile(await students.ExportAsync(request, ct));
    }
}