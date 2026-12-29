
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserManagement.Infrastructure.Data;

namespace UserManagement.API.Controllers;

[ApiController]
[Route("health")]
public class HealthController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public HealthController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetHealth()
    {
        try
        {
            bool databaseConnected =
                await _context.Database.CanConnectAsync();

            if (!databaseConnected)
            {
                return StatusCode(503, new
                {
                    status = "Unhealthy",
                    database = "Unavailable"
                });
            }

            return Ok(new
            {
                status = "Healthy",
                database = "Connected"
            });
        }
        catch
        {
            return StatusCode(503, new
            {
                status = "Unhealthy",
                database = "Unavailable"
            });
        }
    }
}
