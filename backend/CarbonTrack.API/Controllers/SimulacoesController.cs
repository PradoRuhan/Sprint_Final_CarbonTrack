using System.Security.Claims;
using CarbonTrack.API.Data;
using CarbonTrack.API.DTOs;
using CarbonTrack.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarbonTrack.API.Controllers;

[ApiController]
[Route("api/simulacoes")]
[Authorize(Roles = "Produtor")]
public class SimulacoesController : ControllerBase
{
  private readonly AppDbContext _context;

  private const string Metodologia =
      "Estimativa educacional simplificada";

  public SimulacoesController(AppDbContext context)
  {
    _context = context;
  }

  private int UsuarioId =>
      int.Parse(User.FindFirstValue(
          ClaimTypes.NameIdentifier)!);

  // SIMULAÇÃO PÚBLICA - NÃO GRAVA NO BANCO
  [HttpPost("calcular")]
  [AllowAnonymous]
  public IActionResult Calcular(CalculoSimulacaoDto dto)
  {
    var anual = dto.AreaConsiderada * dto.FatorCaptura;

    var total = anual * dto.PeriodoAnos;

    return Ok(new
    {
      dto.AreaConsiderada,
      dto.FatorCaptura,
      dto.PeriodoAnos,
      CarbonoAnual = Math.Round(anual, 4),
      CarbonoEstimado = Math.Round(total, 4),
      Unidade = "tCO2e",
      Metodologia,
      Aviso = "Estimativa ilustrativa, sem validade de certificação."
    });
  }

  // SALVAR SIMULAÇÃO
  [HttpPost]
  public async Task<IActionResult> Post(SimulacaoDto dto)
  {
    var propriedade = await _context.Propriedades
        .FirstOrDefaultAsync(p =>
            p.Id == dto.PropriedadeId &&
            p.UsuarioId == UsuarioId &&
            p.Ativo);

    if (propriedade is null)
      return NotFound();

    if (dto.AreaConsiderada > propriedade.AreaConservacao)
    {
      return BadRequest(new
      {
        mensagem = "A área simulada não pode superar a área de conservação."
      });
    }

    var simulacao = new Simulacao
    {
      PropriedadeId = propriedade.Id,
      AreaConsiderada = dto.AreaConsiderada,
      FatorCaptura = dto.FatorCaptura,
      PeriodoAnos = dto.PeriodoAnos,
      CarbonoEstimado = Math.Round(
            dto.AreaConsiderada *
            dto.FatorCaptura *
            dto.PeriodoAnos, 4),
      Metodologia = Metodologia,
      CriadoEm = DateTime.UtcNow
    };

    _context.Simulacoes.Add(simulacao);

    await _context.SaveChangesAsync();

    return StatusCode(201, new
    {
      simulacao.Id,
      simulacao.PropriedadeId,
      simulacao.AreaConsiderada,
      simulacao.FatorCaptura,
      simulacao.PeriodoAnos,
      simulacao.CarbonoEstimado,
      simulacao.Metodologia,
      simulacao.CriadoEm
    });
  }

  // LISTAR HISTÓRICO DE SIMULAÇÕES
  [HttpGet]
  public async Task<IActionResult> Get()
  {
    var simulacoes = await _context.Simulacoes
        .AsNoTracking()
        .Where(s => s.Propriedade.UsuarioId == UsuarioId)
        .OrderByDescending(s => s.CriadoEm)
        .Select(s => new
        {
          s.Id,
          s.PropriedadeId,
          Propriedade = s.Propriedade.Nome,
          s.AreaConsiderada,
          s.FatorCaptura,
          s.PeriodoAnos,
          s.CarbonoEstimado,
          s.Metodologia,
          s.CriadoEm
        })
        .ToListAsync();

    return Ok(simulacoes);
  }
}
