using System.Security.Claims;
using CarbonTrack.API.Data;
using CarbonTrack.API.DTOs.Auth;
using CarbonTrack.API.Enums;
using CarbonTrack.API.Models;
using CarbonTrack.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarbonTrack.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
  private readonly AppDbContext _context;
  private readonly TokenService _tokenService;
  private readonly IPasswordHasher<Usuario> _passwordHasher;

  public AuthController(
      AppDbContext context,
      TokenService tokenService,
      IPasswordHasher<Usuario> passwordHasher)
  {
    _context = context;
    _tokenService = tokenService;
    _passwordHasher = passwordHasher;
  }

  // ==========================================
  // CADASTRO DE PRODUTOR
  // ==========================================

  [HttpPost("register")]
  [AllowAnonymous]
  public async Task<IActionResult> Register(RegisterDto dto)
  {
    if (!dto.AceiteTermos)
    {
      return BadRequest(new
      {
        mensagem = "É necessário aceitar os termos de uso."
      });
    }

    if (string.IsNullOrWhiteSpace(dto.Nome))
    {
      return BadRequest(new
      {
        mensagem = "Informe um nome válido."
      });
    }

    var email = dto.Email.Trim().ToLowerInvariant();

    var emailExiste = await _context.Usuarios
        .AnyAsync(u => u.Email == email);

    if (emailExiste)
    {
      return Conflict(new
      {
        mensagem = "Este e-mail já está cadastrado."
      });
    }

    var usuario = new Usuario
    {
      Nome = dto.Nome.Trim(),
      Email = email,
      Telefone = dto.Telefone?.Trim(),
      Perfil = PerfilUsuario.Produtor,
      Ativo = true,
      AceiteTermosEm = DateTime.UtcNow,
      CriadoEm = DateTime.UtcNow
    };

    usuario.SenhaHash = _passwordHasher.HashPassword(
        usuario,
        dto.Senha
    );

    _context.Usuarios.Add(usuario);

    try
    {
      await _context.SaveChangesAsync();
    }
    catch (DbUpdateException)
    {
      if (await _context.Usuarios.AsNoTracking()
          .AnyAsync(u => u.Email == email))
      {
        return Conflict(new
        {
          mensagem = "Este e-mail já está cadastrado."
        });
      }

      throw;
    }

    return StatusCode(201, new
    {
      mensagem = "Usuário cadastrado com sucesso.",
      usuario = MapearUsuario(usuario)
    });
  }

  // ==========================================
  // LOGIN
  // ==========================================

  [HttpPost("login")]
  [AllowAnonymous]
  public async Task<IActionResult> Login(LoginDto dto)
  {
    var email = dto.Email.Trim().ToLowerInvariant();

    var usuario = await _context.Usuarios
        .FirstOrDefaultAsync(u => u.Email == email);

    if (usuario is null || !usuario.Ativo)
    {
      return Unauthorized(new
      {
        mensagem = "E-mail ou senha inválidos."
      });
    }

    var resultado = _passwordHasher.VerifyHashedPassword(
        usuario,
        usuario.SenhaHash,
        dto.Senha
    );

    if (resultado == PasswordVerificationResult.Failed)
    {
      return Unauthorized(new
      {
        mensagem = "E-mail ou senha inválidos."
      });
    }

    if (resultado ==
        PasswordVerificationResult.SuccessRehashNeeded)
    {
      usuario.SenhaHash = _passwordHasher.HashPassword(
          usuario,
          dto.Senha);

      await _context.SaveChangesAsync();
    }

    var token = _tokenService.GerarToken(usuario);

    return Ok(new AuthResponseDto
    {
      Token = token.Token,
      ExpiraEm = token.ExpiraEm,
      Usuario = MapearUsuario(usuario)
    });
  }

  // ==========================================
  // PERFIL AUTENTICADO
  // ==========================================

  [HttpGet("me")]
  [Authorize]
  public async Task<IActionResult> Me()
  {
    var identificador = User.FindFirstValue(
        ClaimTypes.NameIdentifier);

    if (!int.TryParse(identificador, out var usuarioId))
    {
      return Unauthorized();
    }

    var usuario = await _context.Usuarios
        .AsNoTracking()
        .FirstOrDefaultAsync(u =>
            u.Id == usuarioId && u.Ativo);

    if (usuario is null)
    {
      return Unauthorized();
    }

    return Ok(MapearUsuario(usuario));
  }

  // ==========================================
  // TESTE DE PERMISSÃO ADMINISTRATIVA
  // ==========================================

  [HttpGet("admin-check")]
  [Authorize(Roles = "Administrador")]
  public IActionResult AdminCheck()
  {
    return Ok(new
    {
      mensagem = "Acesso administrativo autorizado."
    });
  }

  // ==========================================
  // MAPEAMENTO PARA DTO
  // ==========================================

  private static UsuarioDto MapearUsuario(Usuario usuario)
  {
    return new UsuarioDto
    {
      Id = usuario.Id,
      Nome = usuario.Nome,
      Email = usuario.Email,
      Perfil = usuario.Perfil.ToString(),
      Telefone = usuario.Telefone,
      Ativo = usuario.Ativo,
      CriadoEm = usuario.CriadoEm
    };
  }
}
