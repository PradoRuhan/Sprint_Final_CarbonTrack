using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarbonTrack.API.Models;

[Table("documentos")]
public class Documento
{
  [Key]
  public int Id { get; set; }

  public int ProjetoId { get; set; }

  [Required]
  [MaxLength(200)]
  public string Nome { get; set; } = string.Empty;

  [Required]
  [MaxLength(100)]
  public string Tipo { get; set; } = string.Empty;

  [MaxLength(500)]
  public string? Referencia { get; set; }

  public DateTime CriadoEm { get; set; }
      = DateTime.UtcNow;

  public Projeto Projeto { get; set; } = null!;
}
