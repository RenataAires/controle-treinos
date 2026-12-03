using System.Security.Claims;
using api.Services.Interfaces;

namespace api.Services;

public class UsuariaAutenticadaService : IUsuariaAutenticadaService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UsuariaAutenticadaService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public int ObterId()
    {
        var id = _httpContextAccessor.HttpContext?.User
            .FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(id) || !int.TryParse(id, out int usuariaId))
        {
            throw new UnauthorizedAccessException("Usuária não autenticada.");
        }

        return usuariaId;
    }
}