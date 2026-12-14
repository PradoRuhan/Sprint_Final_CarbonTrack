using CarbonTrack.API.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarbonTrack.API.Controllers;

[ApiController]
[Route("api/health")]
public class HealthController : ControllerBase
{
  private readonly AppDbContext _context;

  public HealthController(AppDbContext context)
  {
    _context = context;
  }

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

  [HttpGet("database")]
  public async Task<IActionResult> Database()
  {
    try
    {
      var conectado =
          await _context.Database.CanConnectAsync();

      if (!conectado)
      {
        return StatusCode(503, new
        {
          status = "Indisponivel",
          banco = "MySQL"
        });
      }

      return Ok(new
      {
        sistema = "CarbonTrack API",
        banco = "MySQL",
        status = "Conectado",
        dataHora = DateTime.UtcNow
      });
    }
    catch (Exception)
    {
      return StatusCode(503, new
      {
        status = "Indisponivel",
        mensagem = "Falha na conexão com o banco."
      });
    }
  }
}
