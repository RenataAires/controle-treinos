namespace api.Models;

public class Exercicio
{
    public int Id { get; set; }
    public int UsuariaId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string GrupoMuscular { get; set; } = string.Empty;

    public Usuaria Usuaria { get; set; } = null!;
    public List<SerieTreino> Series { get; set; } = new();
}