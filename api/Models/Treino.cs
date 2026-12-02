namespace api.Models;

public class Treino
{
    public int Id { get; set; }
    public int UsuariaId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Observacoes { get; set; }
    public bool Ativo { get; set; } = true;

    public Usuaria Usuaria { get; set; } = null!;
    public List<SerieTreino> Series { get; set; } = new();
    public List<Sessao> Sessoes { get; set; } = new();
}