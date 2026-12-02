using System.ComponentModel.DataAnnotations;

namespace api.Dtos.Requisicoes;

public class CadastrarUsuariaDto
{
    [Required]
    public string Nome { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MinLength(8)]
    public string Senha { get; set; } = string.Empty;
}