namespace CarbonTrack.API.DTOs.Auth;

public class AuthResponseDto
{
  public string Token { get; set; } = string.Empty;

  public DateTime ExpiraEm { get; set; }

  public UsuarioDto Usuario { get; set; } = new();
}
