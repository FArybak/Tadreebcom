namespace Tadreebcom.Controllers
{
    [Route("api/account")]
    [Authorize(Roles = $"{Roles.Student},{Roles.Company}")]   // the admin lives in configuration
    [EnableRateLimiting(RateLimitPolicies.Sensitive)]          // both actions verify a password
    public sealed class AccountController(IAccountService account) : ApiController
    {
        [HttpPut("password")]
        [ProducesResponseType(Status204NoContent)]
        public async Task<IActionResult> ChangePassword(ChangePasswordRequest request, CancellationToken ct) =>
            RespondNoContent(await account.ChangePasswordAsync(request, ct));

        // POST instead of DELETE: some proxies and clients drop the body of a DELETE request.
        [HttpPost("delete")]
        [ProducesResponseType(Status204NoContent)]
        public async Task<IActionResult> Delete(DeleteAccountRequest request, CancellationToken ct) =>
            RespondNoContent(await account.DeleteAccountAsync(request, ct));
    }
}