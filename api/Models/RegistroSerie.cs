namespace api.Models;

public class RegistroSerie
{
    public int Id { get; set; }
    public int SessaoId { get; set; }
    public int SerieTreinoId { get; set; }
    public decimal? CargaReal { get; set; }
    public int? RepeticoesReal { get; set; }

    public Sessao Sessao { get; set; } = null!;
    public SerieTreino SerieTreino { get; set; } = null!;
}