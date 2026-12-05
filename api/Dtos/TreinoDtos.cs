using System.ComponentModel.DataAnnotations;

namespace api.Dtos;

public class CriarTreinoDTO
{
    [Required]
    public string Nome { get; set; } = string.Empty;

    public string? Observacoes { get; set; }

    [Required]
    public List<SerieTreinoDTO>? Series { get; set; }
}

public class SerieTreinoDTO
{
    [Required]
    public int? ExercicioId { get; set; }

    [Required]
    public int? Ordem { get; set; }

    [Required]
    public int? RepeticoesAlvo { get; set; }

    [Required]
    public decimal? CargaSugerida { get; set; }
}

public class AtualizarTreinoDTO
{
    [Required]
    public string Nome { get; set; } = string.Empty;

    public string? Observacoes { get; set; }

    [Required]
    public List<SerieTreinoDTO>? Series { get; set; }
}

public class TreinoRespostaDTO
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Observacoes { get; set; }
    public List<SerieTreinoRespostaDTO> Series { get; set; } = new();
}

public class SerieTreinoRespostaDTO
{
    public int Id { get; set; }
    public int ExercicioId { get; set; }
    public string NomeExercicio { get; set; } = string.Empty;
    public int Ordem { get; set; }
    public int RepeticoesAlvo { get; set; }
    public decimal CargaSugerida { get; set; }
}