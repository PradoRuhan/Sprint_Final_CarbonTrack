namespace CarbonTrack.API.DTOs.Auth;

public class UsuarioDto
{
  public int Id { get; set; }

  public string Nome { get; set; } = string.Empty;

  public string Email { get; set; } = string.Empty;

  public string Perfil { get; set; } = string.Empty;

  public string? Telefone { get; set; }

  public bool Ativo { get; set; }

  public DateTime CriadoEm { get; set; }
}
