namespace Tadreebcom.Controllers
{
    [Authorize(Roles = Roles.Admin)]
    public abstract class AdminApiController : ApiController;
}