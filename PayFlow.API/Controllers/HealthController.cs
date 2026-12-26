using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PayFlow.API.Data;

namespace PayFlow.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class HealthController : ControllerBase
{
    private readonly PayFlowDbContext _context;
    private readonly ILogger<HealthController> _logger;

    public HealthController(PayFlowDbContext context, ILogger<HealthController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]

    public async Task<IActionResult> Health()
    {
        try
        {
            await _context.Database.OpenConnectionAsync();
            await _context.Database.CloseConnectionAsync();

            return Ok(new
            {
                status = "Healthy",
                service = "PayFlow.API",
                database = "Connected"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database connectivity check failed.");

            return StatusCode(StatusCodes.Status503ServiceUnavailable, new
            {
                status = "Unhealthy",
                service = "PayFlow.API",
                database = "Unavailable"
            });
        }
    }
}
