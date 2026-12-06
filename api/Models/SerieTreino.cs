namespace api.Models;

public class SerieTreino
{
    public int Id { get; set; }
    public int TreinoId { get; set; }
    public int ExercicioId { get; set; }
    public int Ordem { get; set; }
    public int RepeticoesAlvo { get; set; }
    public decimal CargaSugerida { get; set; }
    public bool Ativa { get; set; } = true;

    public Treino Treino { get; set; } = null!;
    public Exercicio Exercicio { get; set; } = null!;
    public List<RegistroSerie> Registros { get; set; } = new();
}