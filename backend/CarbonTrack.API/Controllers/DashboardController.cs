using System.Security.Claims;
using CarbonTrack.API.Data;
using CarbonTrack.API.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarbonTrack.API.Controllers;

[ApiController]
[Route("api/dashboard")]
[Authorize]
public class DashboardController : ControllerBase
{
  private readonly AppDbContext _context;

  public DashboardController(AppDbContext context)
  {
    _context = context;
  }

  private int UsuarioId =>
      int.Parse(User.FindFirstValue(
          ClaimTypes.NameIdentifier)!);

  // DASHBOARD DO PRODUTOR
  [HttpGet("produtor")]
  [Authorize(Roles = "Produtor")]
  public async Task<IActionResult> Produtor()
  {
    var propriedades = await _context.Propriedades
        .AsNoTracking()
        .Where(p => p.UsuarioId == UsuarioId && p.Ativo)
        .Select(p => new
        {
          p.Id,
          p.Nome,
          p.Municipio,
          p.Estado,
          p.AreaTotal,
          p.AreaConservacao
        })
        .ToListAsync();

    var projetos = await _context.Projetos
        .AsNoTracking()
        .Where(p => p.Propriedade.UsuarioId == UsuarioId)
        .Select(p => new
        {
          p.Id,
          p.Nome,
          p.Status,
          p.CriadoEm,
          p.AtualizadoEm
        })
        .ToListAsync();

    var simulacoes = await _context.Simulacoes
        .AsNoTracking()
        .Where(s =>
            s.Propriedade.UsuarioId == UsuarioId &&
            s.Propriedade.Ativo)
        .OrderByDescending(s => s.CriadoEm)
        .ThenByDescending(s => s.Id)
        .Select(s => new
        {
          s.Id,
          s.PropriedadeId,
          s.CarbonoEstimado,
          s.PeriodoAnos,
          s.CriadoEm
        })
        .ToListAsync();

    // Considerar somente a última simulação
    // de cada propriedade para evitar dupla contagem.
    var ultimasSimulacoes = simulacoes
        .GroupBy(s => s.PropriedadeId)
        .Select(g => g.First())
        .ToList();

    var potencialAnual = ultimasSimulacoes
        .Sum(s => s.CarbonoEstimado / s.PeriodoAnos);

    return Ok(new
    {
      TotalPropriedades = propriedades.Count,

      AreaTotal = propriedades.Sum(p => p.AreaTotal),

      AreaConservacao =
            propriedades.Sum(p => p.AreaConservacao),

      TotalProjetos = projetos.Count,

      ProjetosEmAnalise = projetos.Count(p =>
          p.Status == StatusProjeto.EmAnalise),

      ProjetosAptos = projetos.Count(p =>
          p.Status == StatusProjeto.Apto),

      ProjetosComPendencias = projetos.Count(p =>
          p.Status == StatusProjeto.Pendencias),

      TotalSimulacoes = simulacoes.Count,

      PotencialAnualEstimado =
            Math.Round(potencialAnual, 2),

      Propriedades = propriedades,

      Projetos = projetos,

      UltimasSimulacoes = ultimasSimulacoes
    });
  }

  // DASHBOARD DO ADMINISTRADOR
  [HttpGet("admin")]
  [Authorize(Roles = "Administrador")]
  public async Task<IActionResult> Admin()
  {
    var totalProdutores = await _context.Usuarios
        .CountAsync(u =>
            u.Perfil == PerfilUsuario.Produtor && u.Ativo);

    var propriedades = await _context.Propriedades
        .AsNoTracking()
        .Where(p => p.Ativo && p.Usuario.Ativo)
        .Select(p => new
        {
          p.Id,
          p.Estado,
          p.AreaTotal,
          p.AreaConservacao
        })
        .ToListAsync();

    var projetos = await _context.Projetos
        .AsNoTracking()
        .Select(p => new
        {
          p.Id,
          p.Status,
          p.CriadoEm
        })
        .ToListAsync();

    var simulacoes = await _context.Simulacoes
        .AsNoTracking()
        .Where(s => s.Propriedade.Ativo &&
            s.Propriedade.Usuario.Ativo)
        .OrderByDescending(s => s.CriadoEm)
        .ThenByDescending(s => s.Id)
        .Select(s => new
        {
          s.Id,
          s.PropriedadeId,
          s.CarbonoEstimado,
          s.PeriodoAnos
        })
        .ToListAsync();

    var potencialAnual = simulacoes
        .GroupBy(s => s.PropriedadeId)
        .Select(g => g.First())
        .Sum(s => s.CarbonoEstimado / s.PeriodoAnos);

    var projetosPorStatus = Enum
        .GetValues<StatusProjeto>()
        .Select(status => new
        {
          Status = status.ToString(),
          Total = projetos.Count(p => p.Status == status)
        })
        .ToList();

    var propriedadesPorEstado = propriedades
        .GroupBy(p => p.Estado)
        .Select(g => new
        {
          Estado = g.Key,
          Total = g.Count(),
          AreaConservacao =
                g.Sum(p => p.AreaConservacao)
        })
        .ToList();

    var cadastrosPorMes = projetos
        .GroupBy(p => new
        {
          p.CriadoEm.Year,
          p.CriadoEm.Month
        })
        .OrderBy(g => g.Key.Year)
        .ThenBy(g => g.Key.Month)
        .Select(g => new
        {
          Ano = g.Key.Year,
          Mes = g.Key.Month,
          Total = g.Count()
        })
        .ToList();

    return Ok(new
    {
      TotalProdutores = totalProdutores,

      TotalPropriedades = propriedades.Count,

      AreaTotal = propriedades.Sum(p => p.AreaTotal),

      AreaConservacao =
            propriedades.Sum(p => p.AreaConservacao),

      TotalProjetos = projetos.Count,

      ProjetosEmAnalise = projetos.Count(p =>
          p.Status == StatusProjeto.EmAnalise),

      ProjetosAptos = projetos.Count(p =>
          p.Status == StatusProjeto.Apto),

      ProjetosComPendencias = projetos.Count(p =>
          p.Status == StatusProjeto.Pendencias),

      TotalSimulacoes = simulacoes.Count,

      PotencialAnualEstimado =
            Math.Round(potencialAnual, 2),

      ProjetosPorStatus = projetosPorStatus,

      PropriedadesPorEstado = propriedadesPorEstado,

      CadastrosPorMes = cadastrosPorMes
    });
  }
}
