using api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TesteAutenticacaoController : ControllerBase
{
    private readonly IUsuariaAutenticadaService _usuariaAutenticadaService;

    public TesteAutenticacaoController(IUsuariaAutenticadaService usuariaAutenticadaService)
    {
        _usuariaAutenticadaService = usuariaAutenticadaService;
    }

    [HttpGet]
    public IActionResult ObterId()
    {
        int usuariaId = _usuariaAutenticadaService.ObterId();

        return Ok(new { usuariaId });
    }
}