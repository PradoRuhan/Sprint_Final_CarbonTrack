using Microsoft.AspNetCore.Mvc;

namespace CarbonTrack.API.Controllers;

[ApiController]
[Route("api/health")]
public class HealthController : ControllerBase
{
  [HttpGet]
  public IActionResult Get()
  {
    return Ok(new
    {
      sistema = "CarbonTrack API",
      versao = "1.0.0",
      status = "Online",
      ambiente = "ASP.NET Core",
      dataHora = DateTime.UtcNow
    });
  }
}
