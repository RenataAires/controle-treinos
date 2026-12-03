using api.Dtos.Requisicoes;
using api.Dtos.Respostas;

namespace api.Services.Interfaces;

public interface IUsuariaService
{
    Task<UsuariaRespostaDto> CadastrarAsync(CadastrarUsuariaDto dados);
    Task<LoginRespostaDto> LoginAsync(LoginDto dados);
}