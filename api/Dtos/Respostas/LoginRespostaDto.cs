namespace api.Dtos.Respostas;

public class LoginRespostaDto
{
    public string Token { get; set; } = string.Empty;
    public UsuariaRespostaDto Usuaria { get; set; } = new();
}