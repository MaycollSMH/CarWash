using Microsoft.AspNetCore.Mvc;

namespace CarWash.Api.Controllers;

/// <summary>
/// Health check endpoint for load balancers and monitoring systems.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    /// <summary>
    /// Returns the current health status of the API.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult Get() =>
        Ok(new
        {
            Status = "Healthy",
            Timestamp = DateTime.UtcNow,
            Service = "CarWash Middleware API",
            Version = "1.0.0"
        });
}
