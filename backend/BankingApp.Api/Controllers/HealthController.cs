using Microsoft.AspNetCore.Mvc;

namespace BankingApp.Api.Controllers;

// A simple endpoint to check the API is running. The React app calls it on start-up.
[ApiController]
[Route("api/health")]
public class HealthController : ControllerBase
{
    // GET /api/health
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new { status = "ok", time = DateTime.UtcNow });
    }
}
