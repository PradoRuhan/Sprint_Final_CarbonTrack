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
[Route("api/projetos")]
[Authorize(Roles = "Produtor")]
public class ProjetosController : ControllerBase
{
  private readonly AppDbContext _context;

  public ProjetosController(AppDbContext context)
  {
    _context = context;
  }

  private int UsuarioId =>
      int.Parse(User.FindFirstValue(
          ClaimTypes.NameIdentifier)!);

  // LISTAR PROJETOS
  [HttpGet]
  public async Task<IActionResult> Get()
  {
    var projetos = await _context.Projetos
        .AsNoTracking()
        .Where(p => p.Propriedade.UsuarioId == UsuarioId)
        .OrderByDescending(p => p.CriadoEm)
        .Select(p => new
        {
          p.Id,
          p.Nome,
          p.Descricao,
          p.Categoria,
          p.PropriedadeId,
          Propriedade = p.Propriedade.Nome,
          p.Status,
          p.CriadoEm,
          p.AtualizadoEm
        })
        .ToListAsync();

    return Ok(projetos);
  }

  // CRIAR PROJETO
  [HttpPost]
  public async Task<IActionResult> Post(ProjetoDto dto)
  {
    var propriedade = await _context.Propriedades
        .FirstOrDefaultAsync(p =>
            p.Id == dto.PropriedadeId &&
            p.UsuarioId == UsuarioId &&
            p.Ativo);

    if (propriedade is null)
    {
      return NotFound(new
      {
        mensagem = "Propriedade não encontrada."
      });
    }

    var projeto = new Projeto
    {
      PropriedadeId = propriedade.Id,
      Nome = dto.Nome.Trim(),
      Descricao = dto.Descricao,
      Categoria = dto.Categoria.Trim(),
      Status = StatusProjeto.Rascunho,
      CriadoEm = DateTime.UtcNow
    };

    _context.Projetos.Add(projeto);

    await _context.SaveChangesAsync();

    return StatusCode(201, Mapear(projeto));
  }

  // EDITAR PROJETO
  [HttpPut("{id:int}")]
  public async Task<IActionResult> Put(int id, ProjetoDto dto)
  {
    var projeto = await _context.Projetos
        .Include(p => p.Propriedade)
        .FirstOrDefaultAsync(p =>
            p.Id == id &&
            p.Propriedade.UsuarioId == UsuarioId);

    if (projeto is null)
      return NotFound();

    if (projeto.Status != StatusProjeto.Rascunho &&
        projeto.Status != StatusProjeto.Pendencias)
    {
      return Conflict(new
      {
        mensagem = "O projeto não está disponível para edição."
      });
    }

    if (dto.PropriedadeId != projeto.PropriedadeId)
    {
      return BadRequest(new
      {
        mensagem = "Não é permitido alterar a propriedade vinculada."
      });
    }

    projeto.Nome = dto.Nome.Trim();
    projeto.Descricao = dto.Descricao;
    projeto.Categoria = dto.Categoria.Trim();
    projeto.AtualizadoEm = DateTime.UtcNow;

    await _context.SaveChangesAsync();

    return Ok(Mapear(projeto));
  }

  // ENVIAR PARA ANÁLISE
  [HttpPost("{id:int}/enviar")]
  public async Task<IActionResult> Enviar(int id)
  {
    var projeto = await _context.Projetos
        .Include(p => p.Propriedade)
        .FirstOrDefaultAsync(p =>
            p.Id == id &&
            p.Propriedade.UsuarioId == UsuarioId);

    if (projeto is null)
      return NotFound();

    if (projeto.Status != StatusProjeto.Rascunho &&
        projeto.Status != StatusProjeto.Pendencias)
    {
      return Conflict(new
      {
        mensagem = "O projeto não pode ser enviado nesta etapa."
      });
    }

    var statusAnterior = projeto.Status;

    projeto.Status = StatusProjeto.Enviado;
    projeto.AtualizadoEm = DateTime.UtcNow;

    _context.HistoricosStatus.Add(new HistoricoStatus
    {
      ProjetoId = projeto.Id,
      ResponsavelId = UsuarioId,
      StatusAnterior = statusAnterior,
      StatusNovo = StatusProjeto.Enviado,
      Observacao = "Projeto enviado para análise.",
      CriadoEm = DateTime.UtcNow
    });

    await _context.SaveChangesAsync();

    return Ok(Mapear(projeto));
  }

  // CONSULTAR HISTÓRICO
  [HttpGet("{id:int}/historico")]
  public async Task<IActionResult> Historico(int id)
  {
    var existe = await _context.Projetos.AnyAsync(p =>
        p.Id == id &&
        p.Propriedade.UsuarioId == UsuarioId);

    if (!existe)
      return NotFound();

    var historico = await _context.HistoricosStatus
        .AsNoTracking()
        .Where(h => h.ProjetoId == id)
        .OrderBy(h => h.CriadoEm)
        .Select(h => new
        {
          h.Id,
          h.StatusAnterior,
          h.StatusNovo,
          h.Observacao,
          h.CriadoEm,
          Responsavel = h.Responsavel.Nome
        })
        .ToListAsync();

    return Ok(historico);
  }

  private static object Mapear(Projeto p)
  {
    return new
    {
      p.Id,
      p.PropriedadeId,
      p.Nome,
      p.Descricao,
      p.Categoria,
      p.Status,
      p.CriadoEm,
      p.AtualizadoEm
    };
  }
}
