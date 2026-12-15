using System.Security.Claims;
using CarbonTrack.API.Data;
using CarbonTrack.API.DTOs;
using CarbonTrack.API.Enums;
using CarbonTrack.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarbonTrack.API.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Administrador")]
public class AdminController : ControllerBase
{
  private readonly AppDbContext _context;

  public AdminController(AppDbContext context)
  {
    _context = context;
  }

  private int UsuarioId =>
      int.Parse(User.FindFirstValue(
          ClaimTypes.NameIdentifier)!);

  // LISTAR USUÁRIOS
  [HttpGet("usuarios")]
  public async Task<IActionResult> Usuarios()
  {
    var usuarios = await _context.Usuarios
        .AsNoTracking()
        .OrderByDescending(u => u.CriadoEm)
        .Select(u => new
        {
          u.Id,
          u.Nome,
          u.Email,
          u.Perfil,
          u.Ativo,
          u.CriadoEm,
          TotalPropriedades =
                u.Propriedades.Count(p => p.Ativo)
        })
        .ToListAsync();

    return Ok(usuarios);
  }

  // LISTAR TODOS OS PROJETOS
  [HttpGet("projetos")]
  public async Task<IActionResult> Projetos(
      [FromQuery] StatusProjeto? status)
  {
    var consulta = _context.Projetos.AsNoTracking();

    if (status.HasValue)
    {
      consulta = consulta.Where(p => p.Status == status.Value);
    }

    var projetos = await consulta
        .OrderByDescending(p => p.CriadoEm)
        .Select(p => new
        {
          p.Id,
          p.Nome,
          p.Descricao,
          p.Categoria,
          p.Status,
          p.CriadoEm,
          p.AtualizadoEm,
          Propriedade = p.Propriedade.Nome,
          Produtor = p.Propriedade.Usuario.Nome,
          Municipio = p.Propriedade.Municipio,
          Estado = p.Propriedade.Estado,
          AreaConservacao =
                p.Propriedade.AreaConservacao
        })
        .ToListAsync();

    return Ok(projetos);
  }

  // ATUALIZAR STATUS DE UM PROJETO
  [HttpPatch("projetos/{id:int}/status")]
  public async Task<IActionResult> AtualizarStatus(
      int id, AtualizarStatusDto dto)
  {
    var projeto = await _context.Projetos
        .FirstOrDefaultAsync(p => p.Id == id);

    if (projeto is null)
      return NotFound();

    if (!TransicaoPermitida(projeto.Status, dto.Status))
    {
      return Conflict(new
      {
        mensagem = "Transição de status não permitida."
      });
    }

    if ((dto.Status == StatusProjeto.Pendencias ||
         dto.Status == StatusProjeto.NaoAprovado) &&
        string.IsNullOrWhiteSpace(dto.Observacao))
    {
      return BadRequest(new
      {
        mensagem = "Informe a justificativa da análise."
      });
    }

    var statusAnterior = projeto.Status;

    projeto.Status = dto.Status;
    projeto.AtualizadoEm = DateTime.UtcNow;

    _context.HistoricosStatus.Add(new HistoricoStatus
    {
      ProjetoId = projeto.Id,
      ResponsavelId = UsuarioId,
      StatusAnterior = statusAnterior,
      StatusNovo = dto.Status,
      Observacao = dto.Observacao,
      CriadoEm = DateTime.UtcNow
    });

    await _context.SaveChangesAsync();

    return Ok(new
    {
      mensagem = "Status atualizado com sucesso.",
      projeto.Id,
      Status = projeto.Status.ToString(),
      projeto.AtualizadoEm
    });
  }

  // REGRAS DE TRANSIÇÃO
  private static bool TransicaoPermitida(
      StatusProjeto atual, StatusProjeto novo)
  {
    return atual switch
    {
      StatusProjeto.Enviado =>
          novo == StatusProjeto.EmAnalise,

      StatusProjeto.EmAnalise =>
          novo == StatusProjeto.Pendencias ||
          novo == StatusProjeto.Apto ||
          novo == StatusProjeto.NaoAprovado,

      StatusProjeto.Apto =>
          novo == StatusProjeto.Arquivado,

      StatusProjeto.NaoAprovado =>
          novo == StatusProjeto.Arquivado,

      _ => false
    };
  }
}
