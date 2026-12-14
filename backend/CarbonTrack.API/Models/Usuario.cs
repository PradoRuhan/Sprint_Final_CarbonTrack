using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CarbonTrack.API.Enums;

namespace CarbonTrack.API.Models;

[Table("usuarios")]
public class Usuario
{
  [Key]
  public int Id { get; set; }

  [Required]
  [MaxLength(150)]
  public string Nome { get; set; } = string.Empty;

  [Required]
  [EmailAddress]
  [MaxLength(150)]
  public string Email { get; set; } = string.Empty;

  [Required]
  [MaxLength(500)]
  public string SenhaHash { get; set; } = string.Empty;

  [MaxLength(20)]
  public string? Telefone { get; set; }

  public PerfilUsuario Perfil { get; set; }
      = PerfilUsuario.Produtor;

  public bool Ativo { get; set; } = true;

  public DateTime? AceiteTermosEm { get; set; }

  public DateTime CriadoEm { get; set; }
      = DateTime.UtcNow;

  public ICollection<Propriedade> Propriedades { get; set; }
      = new List<Propriedade>();
}
