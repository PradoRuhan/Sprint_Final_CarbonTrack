using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarbonTrack.API.Models;

[Table("simulacoes")]
public class Simulacao
{
  [Key]
  public int Id { get; set; }

  public int PropriedadeId { get; set; }

  [Column(TypeName = "decimal(12,2)")]
  public decimal AreaConsiderada { get; set; }

  [Column(TypeName = "decimal(10,4)")]
  public decimal FatorCaptura { get; set; }

  public int PeriodoAnos { get; set; }

  [Column(TypeName = "decimal(18,4)")]
  public decimal CarbonoEstimado { get; set; }

  [Required]
  [MaxLength(150)]
  public string Metodologia { get; set; }
      = "Estimativa educacional simplificada";

  public DateTime CriadoEm { get; set; }
      = DateTime.UtcNow;

  public Propriedade Propriedade { get; set; } = null!;
}
