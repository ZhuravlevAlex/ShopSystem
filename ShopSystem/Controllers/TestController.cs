using Microsoft.AspNetCore.Mvc;

namespace Orders.Service.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            Message = "Orders Service is working!",
            Timestamp = DateTime.UtcNow,
            Version = "1.0"
        });
    }

    [HttpGet("health")]
    public IActionResult HealthCheck()
    {
        return Ok(new
        {
            Status = "Healthy",
            Service = "Orders.Service",
            Time = DateTime.UtcNow
        });
    }
}