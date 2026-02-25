using Microsoft.AspNetCore.Mvc;

namespace SSR_Admin.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HelloController : ControllerBase
{
    [HttpGet]
    public ActionResult<string> Get()
    {
        return Ok("hello world");
    }
}
