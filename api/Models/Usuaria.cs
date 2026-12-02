namespace api.Models;

public class Usuaria
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string SenhaHash { get; set; } = string.Empty;

    public List<Exercicio> Exercicios { get; set; } = new();
    public List<Treino> Treinos { get; set; } = new();
}