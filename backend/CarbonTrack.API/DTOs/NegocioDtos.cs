using System.ComponentModel.DataAnnotations;
using CarbonTrack.API.Enums;

namespace CarbonTrack.API.DTOs;

// ============================================
// PROPRIEDADES RURAIS
// ============================================

public class PropriedadeDto
{
  [Required]
  [StringLength(150, MinimumLength = 3)]
  public string Nome { get; set; } = string.Empty;

  [Required]
  [MaxLength(100)]
  public string Municipio { get; set; } = string.Empty;

  [Required]
  [RegularExpression("^[A-Za-z]{2}$")]
  public string Estado { get; set; } = string.Empty;

  [Range(typeof(decimal), "0.01", "9999999999.99",
      ParseLimitsInInvariantCulture = true,
      ConvertValueInInvariantCulture = true)]
  public decimal AreaTotal { get; set; }

  [Range(typeof(decimal), "0", "9999999999.99",
      ParseLimitsInInvariantCulture = true,
      ConvertValueInInvariantCulture = true)]
  public decimal AreaConservacao { get; set; }

  [MaxLength(100)]
  public string? TipoPropriedade { get; set; }

  [MaxLength(100)]
  public string? TipoVegetacao { get; set; }
}

// ============================================
// PROJETOS AMBIENTAIS
// ============================================

public class ProjetoDto
{
  [Range(1, int.MaxValue)]
  public int PropriedadeId { get; set; }

  [Required]
  [StringLength(150, MinimumLength = 3)]
  public string Nome { get; set; } = string.Empty;

  [MaxLength(2000)]
  public string? Descricao { get; set; }

  [Required]
  [MaxLength(100)]
  public string Categoria { get; set; } = string.Empty;
}

// ============================================
// SIMULADOR DE CARBONO
// ============================================

public class CalculoSimulacaoDto
{
  [Range(typeof(decimal), "0.01", "10000000",
      ParseLimitsInInvariantCulture = true,
      ConvertValueInInvariantCulture = true)]
  public decimal AreaConsiderada { get; set; }

  [Range(typeof(decimal), "0.0001", "100",
      ParseLimitsInInvariantCulture = true,
      ConvertValueInInvariantCulture = true)]
  public decimal FatorCaptura { get; set; }

  [Range(1, 100)]
  public int PeriodoAnos { get; set; }
}

public class SimulacaoDto : CalculoSimulacaoDto
{
  [Range(1, int.MaxValue)]
  public int PropriedadeId { get; set; }
}

// ============================================
// ANÁLISE ADMINISTRATIVA
// ============================================

public class AtualizarStatusDto
{
  [EnumDataType(typeof(StatusProjeto))]
  public StatusProjeto Status { get; set; }

  [MaxLength(1000)]
  public string? Observacao { get; set; }
}
