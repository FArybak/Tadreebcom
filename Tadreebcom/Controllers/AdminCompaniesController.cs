namespace Tadreebcom.Controllers
{
    [Route("api/admin/companies")]
    public sealed class AdminCompaniesController(IAdminCompanyService companies) : AdminApiController
    {
        [HttpGet]
        [ProducesResponseType<PagedResult<AdminCompanyDto>>(Status200OK)]
        public async Task<IActionResult> Search([FromQuery] AdminCompaniesRequest request, CancellationToken ct) =>
            Respond(await companies.SearchAsync(request, ct));

        // Feeds the Pending / Approved / Rejected tabs.
        [HttpGet("counts")]
        [ProducesResponseType<AdminCompanyCountsDto>(Status200OK)]
        public async Task<IActionResult> GetCounts(CancellationToken ct) =>
            Respond(await companies.GetCountsAsync(ct));

        // Same filters as the list; paging is ignored.
        [HttpGet("export")]
        [ProducesResponseType<FileContentResult>(Status200OK, CsvFile.ContentType)]
        public async Task<IActionResult> Export([FromQuery] AdminCompaniesRequest request, CancellationToken ct) =>
            RespondFile(await companies.ExportAsync(request, ct));

        [HttpPut("{id:int}/status")]
        [ProducesResponseType(Status204NoContent)]
        public async Task<IActionResult> SetStatus(int id, SetCompanyStatusRequest request, CancellationToken ct) =>
            RespondNoContent(await companies.SetStatusAsync(id, request, ct));

        [HttpDelete("{id:int}")]
        [ProducesResponseType(Status204NoContent)]
        public async Task<IActionResult> Delete(int id, CancellationToken ct) =>
            RespondNoContent(await companies.DeleteAsync(id, ct));
    }
}