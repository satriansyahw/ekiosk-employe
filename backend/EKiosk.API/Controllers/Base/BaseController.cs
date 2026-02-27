using Asp.Versioning;
using EKiosk.Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace EKiosk.API.Controllers.Base;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public abstract class BaseController : ControllerBase
{
    protected IActionResult HandleResult(Result result)
    {
        if (result.IsSuccess) return Ok();
        return BadRequest(new { error = result.Error });
    }

    protected IActionResult HandleResult<T>(Result<T> result)
    {
        if (result.IsSuccess) return Ok(result.Value);
        
        if (result.Error?.Contains("not found", StringComparison.OrdinalIgnoreCase) == true)
            return NotFound(new { error = result.Error });

        return BadRequest(new { error = result.Error });
    }
}
