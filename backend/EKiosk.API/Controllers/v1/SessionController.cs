using EKiosk.API.Controllers.Base;
using EKiosk.Application.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EKiosk.API.Controllers.v1;

public class SessionController : BaseController
{
    [Authorize]
    [HttpGet("verify")]
    public IActionResult Verify()
    {
        return Ok(Result.Success());
    }

    [HttpGet("heartbeat")]
    public IActionResult Heartbeat()
    {
        return Ok(new { status = "Healthy", timestamp = DateTime.UtcNow });
    }
}
