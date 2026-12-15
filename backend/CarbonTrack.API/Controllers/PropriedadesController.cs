using System.Security.Claims;
using CarbonTrack.API.Data;
using CarbonTrack.API.DTOs;
using CarbonTrack.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarbonTrack.API.Controllers;

[ApiController]
[Route("api/propriedades")]
[Authorize(Roles = "Produtor")]
public class PropriedadesController : ControllerBase
{
  private readonly AppDbContext _context;

  public PropriedadesController(AppDbContext context)
  {
    _context = context;
  }

  private int UsuarioId =>
      int.Parse(User.FindFirstValue(
          ClaimTypes.NameIdentifier)!);

  // LISTAR PROPRIEDADES DO PRODUTOR
  [HttpGet]
  public async Task<IActionResult> Get()
  {
    var propriedades = await _context.Propriedades
        .AsNoTracking()
        .Where(p => p.UsuarioId == UsuarioId && p.Ativo)
        .OrderByDescending(p => p.CriadoEm)
        .Select(p => new
        {
          p.Id,
          p.Nome,
          p.Municipio,
          p.Estado,
          p.AreaTotal,
          p.AreaConservacao,
          p.TipoPropriedade,
          p.TipoVegetacao,
          p.Ativo,
          p.CriadoEm
        })
        .ToListAsync();

    return Ok(propriedades);
  }

  // CONSULTAR UMA PROPRIEDADE
  [HttpGet("{id:int}")]
  public async Task<IActionResult> GetById(int id)
  {
    var propriedade = await _context.Propriedades
        .AsNoTracking()
        .FirstOrDefaultAsync(p =>
            p.Id == id &&
            p.UsuarioId == UsuarioId &&
            p.Ativo);

    if (propriedade is null)
      return NotFound();

    return Ok(Mapear(propriedade));
  }

  // CADASTRAR PROPRIEDADE
  [HttpPost]
  public async Task<IActionResult> Post(PropriedadeDto dto)
  {
    if (dto.AreaConservacao > dto.AreaTotal)
    {
      return BadRequest(new
      {
        mensagem = "A área de conservação não pode superar a área total."
      });
    }

    var propriedade = new Propriedade
    {
      UsuarioId = UsuarioId,
      Nome = dto.Nome.Trim(),
      Municipio = dto.Municipio.Trim(),
      Estado = dto.Estado.Trim().ToUpperInvariant(),
      AreaTotal = dto.AreaTotal,
      AreaConservacao = dto.AreaConservacao,
      TipoPropriedade = dto.TipoPropriedade,
      TipoVegetacao = dto.TipoVegetacao,
      Ativo = true,
      CriadoEm = DateTime.UtcNow
    };

    _context.Propriedades.Add(propriedade);

    await _context.SaveChangesAsync();

    return CreatedAtAction(
        nameof(GetById),
        new { id = propriedade.Id },
        Mapear(propriedade));
  }

  // ATUALIZAR PROPRIEDADE
  [HttpPut("{id:int}")]
  public async Task<IActionResult> Put(
      int id, PropriedadeDto dto)
  {
    var propriedade = await _context.Propriedades
        .FirstOrDefaultAsync(p =>
            p.Id == id &&
            p.UsuarioId == UsuarioId &&
            p.Ativo);

    if (propriedade is null)
      return NotFound();

    if (dto.AreaConservacao > dto.AreaTotal)
    {
      return BadRequest(new
      {
        mensagem = "A área de conservação não pode superar a área total."
      });
    }

    propriedade.Nome = dto.Nome.Trim();
    propriedade.Municipio = dto.Municipio.Trim();
    propriedade.Estado = dto.Estado.ToUpperInvariant();
    propriedade.AreaTotal = dto.AreaTotal;
    propriedade.AreaConservacao = dto.AreaConservacao;
    propriedade.TipoPropriedade = dto.TipoPropriedade;
    propriedade.TipoVegetacao = dto.TipoVegetacao;

    await _context.SaveChangesAsync();

    return Ok(Mapear(propriedade));
  }

  // DESATIVAR PROPRIEDADE
  [HttpDelete("{id:int}")]
  public async Task<IActionResult> Delete(int id)
  {
    var propriedade = await _context.Propriedades
        .FirstOrDefaultAsync(p =>
            p.Id == id &&
            p.UsuarioId == UsuarioId &&
            p.Ativo);

    if (propriedade is null)
      return NotFound();

    var possuiProjetos = await _context.Projetos
        .AnyAsync(p => p.PropriedadeId == id);

    if (possuiProjetos)
    {
      return Conflict(new
      {
        mensagem = "A propriedade possui projetos vinculados."
      });
    }

    propriedade.Ativo = false;

    await _context.SaveChangesAsync();

    return NoContent();
  }

  private static object Mapear(Propriedade p)
  {
    return new
    {
      p.Id,
      p.Nome,
      p.Municipio,
      p.Estado,
      p.AreaTotal,
      p.AreaConservacao,
      p.TipoPropriedade,
      p.TipoVegetacao,
      p.Ativo,
      p.CriadoEm
    };
  }
}
