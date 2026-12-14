using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarbonTrack.API.Models;

[Table("propriedades")]
public class Propriedade
{
  [Key]
  public int Id { get; set; }

  public int UsuarioId { get; set; }

  [Required]
  [MaxLength(150)]
  public string Nome { get; set; } = string.Empty;

  [Required]
  [MaxLength(100)]
  public string Municipio { get; set; } = string.Empty;

  [Required]
  [MaxLength(2)]
  public string Estado { get; set; } = string.Empty;

  [Column(TypeName = "decimal(12,2)")]
  public decimal AreaTotal { get; set; }

  [Column(TypeName = "decimal(12,2)")]
  public decimal AreaConservacao { get; set; }

  [MaxLength(100)]
  public string? TipoPropriedade { get; set; }

  [MaxLength(100)]
  public string? TipoVegetacao { get; set; }

  public bool Ativo { get; set; } = true;

  public DateTime CriadoEm { get; set; }
      = DateTime.UtcNow;

  public Usuario Usuario { get; set; } = null!;

  public ICollection<Projeto> Projetos { get; set; }
      = new List<Projeto>();

  public ICollection<Simulacao> Simulacoes { get; set; }
      = new List<Simulacao>();
}
