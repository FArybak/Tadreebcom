namespace Tadreebcom.Controllers
{
    [Route("api/students/me")]
    [Authorize(Roles = Roles.Student)]
    public sealed class StudentsController(
        IStudentService students,
        IInternshipApplicationService applications,
        ISavedInternshipService saved) : ApiController
    {
        [HttpGet]
        [ProducesResponseType<StudentProfileDto>(Status200OK)]
        public async Task<IActionResult> GetProfile(CancellationToken ct) =>
            Respond(await students.GetProfileAsync(ct));

        [HttpPut]
        [ProducesResponseType(Status204NoContent)]
        public async Task<IActionResult> UpdateProfile(UpdateStudentProfileRequest request, CancellationToken ct) =>
            RespondNoContent(await students.UpdateProfileAsync(request, ct));

        [HttpGet("dashboard")]
        [ProducesResponseType<StudentDashboardDto>(Status200OK)]
        public async Task<IActionResult> GetDashboard(CancellationToken ct)
        {
            // One after the other on purpose: both services share one scoped DbContext, which is not thread-safe.
            var stats = await applications.GetMyStatsAsync(ct);
            if (stats.IsError) return ErrorResult(stats.Errors);

            var savedCount = await saved.GetMyCountAsync(ct);
            if (savedCount.IsError) return ErrorResult(savedCount.Errors);

            return Ok(new StudentDashboardDto(stats.Value, savedCount.Value));
        }
    }
}