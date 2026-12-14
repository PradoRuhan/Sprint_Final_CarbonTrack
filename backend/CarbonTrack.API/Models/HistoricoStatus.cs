using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CarbonTrack.API.Enums;

namespace CarbonTrack.API.Models;

[Table("historico_status")]
public class HistoricoStatus
{
  [Key]
  public int Id { get; set; }

  public int ProjetoId { get; set; }

  public int ResponsavelId { get; set; }

  public StatusProjeto StatusAnterior { get; set; }

  public StatusProjeto StatusNovo { get; set; }

  [MaxLength(1000)]
  public string? Observacao { get; set; }

  public DateTime CriadoEm { get; set; }
      = DateTime.UtcNow;

  public Projeto Projeto { get; set; } = null!;

  public Usuario Responsavel { get; set; } = null!;
}
