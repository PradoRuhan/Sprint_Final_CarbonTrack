using System.ComponentModel.DataAnnotations;

namespace CarbonTrack.API.DTOs.Auth;

public class LoginDto
{
  [Required]
  [EmailAddress]
  [MaxLength(150)]
  public string Email { get; set; } = string.Empty;

  [Required]
  [MaxLength(128)]
  public string Senha { get; set; } = string.Empty;
}
