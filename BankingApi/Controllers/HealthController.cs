using Microsoft.AspNetCore.Mvc;

namespace BankingApi.Controllers
{
    /// <summary>
    /// Health-check endpoint used by Docker Compose healthcheck.
    /// GET /api/health  → 200 OK  { "status": "healthy", "timestamp": "..." }
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class HealthController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
            => Ok(new { status = "healthy", timestamp = DateTime.UtcNow, version = "3.0" });
    }
}
