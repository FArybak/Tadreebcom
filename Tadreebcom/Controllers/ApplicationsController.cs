namespace Tadreebcom.Controllers
{
    // The routes live under api/ so they can read naturally: a student applies TO an internship,
    // and a company lists the applicants OF an internship.
    [Route("api")]
    public sealed class ApplicationsController(IInternshipApplicationService applications) : ApiController
    {
        // ---------- Student ----------

        [HttpPost("internships/{internshipId:int}/applications"), Authorize(Roles = Roles.Student)]
        [ProducesResponseType(Status201Created)]
        public async Task<IActionResult> Apply(int internshipId, CancellationToken ct) =>
            Respond(await applications.ApplyAsync(internshipId, ct), _ => StatusCode(Status201Created));

        [HttpGet("applications/mine"), Authorize(Roles = Roles.Student)]
        [ProducesResponseType<PagedResult<StudentApplicationDto>>(Status200OK)]
        public async Task<IActionResult> ListMine([FromQuery] PageRequest request, CancellationToken ct) =>
            Respond(await applications.ListMineAsync(request, ct));

        [HttpGet("applications/mine/stats"), Authorize(Roles = Roles.Student)]
        [ProducesResponseType<ApplicationStatsDto>(Status200OK)]
        public async Task<IActionResult> GetMyStats(CancellationToken ct) =>
            Respond(await applications.GetMyStatsAsync(ct));

        // Only a pending application can be withdrawn.
        [HttpDelete("applications/{applicationId:int}"), Authorize(Roles = Roles.Student)]
        [ProducesResponseType(Status204NoContent)]
        public async Task<IActionResult> Withdraw(int applicationId, CancellationToken ct) =>
            RespondNoContent(await applications.WithdrawAsync(applicationId, ct));

        // ---------- Company ----------

        [HttpGet("internships/{internshipId:int}/applicants"), Authorize(Roles = Roles.Company)]
        [ProducesResponseType<PagedResult<ApplicantDto>>(Status200OK)]
        public async Task<IActionResult> ListApplicants(
            int internshipId, [FromQuery] ApplicantsRequest request, CancellationToken ct) =>
            Respond(await applications.ListApplicantsAsync(internshipId, request, ct));

        [HttpPut("applications/{applicationId:int}/status"), Authorize(Roles = Roles.Company)]
        [ProducesResponseType(Status204NoContent)]
        public async Task<IActionResult> SetStatus(
            int applicationId, SetApplicationStatusRequest request, CancellationToken ct) =>
            RespondNoContent(await applications.SetStatusAsync(applicationId, request, ct));
    }
}