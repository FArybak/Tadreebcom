namespace Tadreebcom.Controllers
{
    [Route("api/auth")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitPolicies.Auth)]
    public sealed class AuthController(IAuthService auth) : ApiController
    {
        [HttpPost("register/student")]
        [ProducesResponseType(Status201Created)]
        public async Task<IActionResult> RegisterStudent(RegisterStudentRequest request, CancellationToken ct) =>
            Respond(await auth.RegisterStudentAsync(request, ct), _ => StatusCode(Status201Created));

        // The company starts as Pending and cannot log in until an admin approves it.
        [HttpPost("register/company")]
        [ProducesResponseType(Status201Created)]
        public async Task<IActionResult> RegisterCompany(RegisterCompanyRequest request, CancellationToken ct) =>
            Respond(await auth.RegisterCompanyAsync(request, ct), _ => StatusCode(Status201Created));

        [HttpPost("login")]
        [ProducesResponseType<AuthResponse>(Status200OK)]
        public async Task<IActionResult> Login(LoginRequest request, CancellationToken ct) =>
            Respond(await auth.LoginAsync(request, ct));
    }
}