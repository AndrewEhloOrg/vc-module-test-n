using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Permissions = AndrewEhloOrg.TestN.Core.ModuleConstants.Security.Permissions;

namespace AndrewEhloOrg.TestN.Web.Controllers.Api;

[Authorize]
[Route("api/test-n")]
public class TestNController : Controller
{
    // GET: api/test-n
    /// <summary>
    /// Get message
    /// </summary>
    /// <remarks>Return "Hello world!" message</remarks>
    [HttpGet]
    [Route("")]
    [Authorize(Permissions.Read)]
    public ActionResult<string> Get()
    {
        return Ok(new { result = "Hello world!" });
    }
}
