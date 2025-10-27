using Microsoft.AspNetCore.Mvc;

namespace OnlineLessons.Api.Controllers;

public sealed class DiagnosticsController : ApiControllerBase
{
    [HttpGet("ping")]
    public IActionResult Ping()
    {
        return Ok(new
        {
            Message = "pong",
            Timestamp = DateTime.UtcNow,
        });
    }
}
