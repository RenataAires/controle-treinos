using api.Models;

namespace api.Repositories.Interfaces;

public interface IUsuariaRepository
{
    Task<bool> EmailExisteAsync(string email);
    Task<Usuaria?> BuscarPorEmailAsync(string email);
    Task AdicionarAsync(Usuaria usuaria);
}