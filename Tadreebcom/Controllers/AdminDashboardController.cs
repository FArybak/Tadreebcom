namespace Tadreebcom.Controllers
{
    [Route("api/admin/dashboard")]
    public sealed class AdminDashboardController(IAdminDashboardService dashboard) : AdminApiController
    {
        [HttpGet]
        [ProducesResponseType<AdminDashboardDto>(Status200OK)]
        public async Task<IActionResult> Get(CancellationToken ct) =>
            Respond(await dashboard.GetAsync(ct));
    }
}