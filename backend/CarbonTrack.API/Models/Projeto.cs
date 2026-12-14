using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CarbonTrack.API.Enums;

namespace CarbonTrack.API.Models;

[Table("projetos")]
public class Projeto
{
  [Key]
  public int Id { get; set; }

  public int PropriedadeId { get; set; }

  [Required]
  [MaxLength(150)]
  public string Nome { get; set; } = string.Empty;

  [MaxLength(2000)]
  public string? Descricao { get; set; }

  [Required]
  [MaxLength(100)]
  public string Categoria { get; set; } = string.Empty;

  public StatusProjeto Status { get; set; }
      = StatusProjeto.Rascunho;

  public DateTime CriadoEm { get; set; }
      = DateTime.UtcNow;

  public DateTime? AtualizadoEm { get; set; }

  public Propriedade Propriedade { get; set; } = null!;

  public ICollection<HistoricoStatus> Historicos { get; set; }
      = new List<HistoricoStatus>();

  public ICollection<Documento> Documentos { get; set; }
      = new List<Documento>();
}
