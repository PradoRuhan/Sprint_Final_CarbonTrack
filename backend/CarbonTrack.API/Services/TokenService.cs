using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CarbonTrack.API.Models;
using Microsoft.IdentityModel.Tokens;

namespace CarbonTrack.API.Services;

public class TokenService
{
  private readonly IConfiguration _configuration;

  public TokenService(IConfiguration configuration)
  {
    _configuration = configuration;
  }

  public (string Token, DateTime ExpiraEm)
      GerarToken(Usuario usuario)
  {
    var chave = _configuration["Jwt:Key"]
        ?? throw new InvalidOperationException(
            "Chave JWT não configurada.");

    var issuer = _configuration["Jwt:Issuer"];
    var audience = _configuration["Jwt:Audience"];

    var minutos = _configuration.GetValue<int>(
        "Jwt:ExpirationMinutes", 120);

    var expiracao = DateTime.UtcNow.AddMinutes(minutos);

    var claims = new List<Claim>
        {
            new Claim(
                ClaimTypes.NameIdentifier,
                usuario.Id.ToString()),

            new Claim(
                ClaimTypes.Name,
                usuario.Nome),

            new Claim(
                ClaimTypes.Email,
                usuario.Email),

            new Claim(
                ClaimTypes.Role,
                usuario.Perfil.ToString()),

            new Claim(
                JwtRegisteredClaimNames.Jti,
                Guid.NewGuid().ToString())
        };

    var securityKey = new SymmetricSecurityKey(
        Encoding.UTF8.GetBytes(chave));

    var credentials = new SigningCredentials(
        securityKey,
        SecurityAlgorithms.HmacSha256);

    var token = new JwtSecurityToken(
        issuer: issuer,
        audience: audience,
        claims: claims,
        notBefore: DateTime.UtcNow,
        expires: expiracao,
        signingCredentials: credentials
    );

    return (
        new JwtSecurityTokenHandler().WriteToken(token),
        expiracao
    );
  }
}
