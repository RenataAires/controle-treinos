namespace api.Models;

public class Sessao
{
    public int Id { get; set; }
    public int TreinoId { get; set; }
    public DateTime  DataRealizacao { get; set; }
    
    public Treino Treino { get; set; } = null!;
    public List<RegistroSerie> Registros { get; set; } = new();
}