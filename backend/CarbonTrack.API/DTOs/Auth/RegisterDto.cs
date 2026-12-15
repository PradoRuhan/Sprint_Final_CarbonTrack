using System.ComponentModel.DataAnnotations;

namespace CarbonTrack.API.DTOs.Auth;

public class RegisterDto
{
  [Required(ErrorMessage = "Informe seu nome.")]
  [StringLength(150, MinimumLength = 3)]
  public string Nome { get; set; } = string.Empty;

  [Required(ErrorMessage = "Informe seu e-mail.")]
  [EmailAddress(ErrorMessage = "E-mail inválido.")]
  [MaxLength(150)]
  public string Email { get; set; } = string.Empty;

  [Required(ErrorMessage = "Informe uma senha.")]
  [StringLength(128, MinimumLength = 8,
      ErrorMessage = "A senha deve possuir entre 8 e 128 caracteres.")]
  public string Senha { get; set; } = string.Empty;

  [Required]
  [Compare(nameof(Senha),
      ErrorMessage = "As senhas não coincidem.")]
  public string ConfirmarSenha { get; set; } = string.Empty;

  [MaxLength(20)]
  public string? Telefone { get; set; }

  public bool AceiteTermos { get; set; }
}
