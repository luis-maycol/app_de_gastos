using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GastosApi.Models;
using GastosApi.Services;
using System.Security.Claims;

namespace GastosApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RecomendacionesController : ControllerBase
{
    private readonly RecomendacionService _recomendacionService;

    public RecomendacionesController(RecomendacionService recomendacionService)
    {
        _recomendacionService = recomendacionService;
    }

    private int GetUsuarioId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.Parse(userIdClaim ?? "0");
    }

    [HttpGet]
    public async Task<ActionResult<ResumenFinanciero>> GetResumenYRecomendaciones([FromQuery] int meses = 1)
    {
        var usuarioId = GetUsuarioId();
        var resumen = await _recomendacionService.ObtenerResumenYRecomendaciones(usuarioId, meses);
        return Ok(resumen);
    }
}
