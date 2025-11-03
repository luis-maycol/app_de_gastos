using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GastosApi.Data;
using GastosApi.Models;
using System.Security.Claims;

namespace GastosApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TransaccionesController : ControllerBase
{
    private readonly AppDbContext _context;

    public TransaccionesController(AppDbContext context)
    {
        _context = context;
    }

    private int GetUsuarioId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.Parse(userIdClaim ?? "0");
    }

    [HttpGet]
    public async Task<ActionResult<List<TransaccionDto>>> GetTransacciones()
    {
        var usuarioId = GetUsuarioId();
        
        var transacciones = await _context.Transacciones
            .Where(t => t.UsuarioId == usuarioId)
            .OrderByDescending(t => t.Fecha)
            .Select(t => new TransaccionDto
            {
                Id = t.Id,
                Tipo = t.Tipo,
                Monto = t.Monto,
                Categoria = t.Categoria,
                Descripcion = t.Descripcion,
                Fecha = t.Fecha
            })
            .ToListAsync();

        return Ok(transacciones);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TransaccionDto>> GetTransaccion(int id)
    {
        var usuarioId = GetUsuarioId();
        
        var transaccion = await _context.Transacciones
            .Where(t => t.Id == id && t.UsuarioId == usuarioId)
            .Select(t => new TransaccionDto
            {
                Id = t.Id,
                Tipo = t.Tipo,
                Monto = t.Monto,
                Categoria = t.Categoria,
                Descripcion = t.Descripcion,
                Fecha = t.Fecha
            })
            .FirstOrDefaultAsync();

        if (transaccion == null)
            return NotFound();

        return Ok(transaccion);
    }

    [HttpPost]
    public async Task<ActionResult<TransaccionDto>> CreateTransaccion([FromBody] TransaccionDto dto)
    {
        var usuarioId = GetUsuarioId();

        var transaccion = new Transaccion
        {
            UsuarioId = usuarioId,
            Tipo = dto.Tipo,
            Monto = dto.Monto,
            Categoria = dto.Categoria,
            Descripcion = dto.Descripcion,
            Fecha = dto.Fecha == default ? DateTime.UtcNow : dto.Fecha
        };

        _context.Transacciones.Add(transaccion);
        await _context.SaveChangesAsync();

        dto.Id = transaccion.Id;
        return CreatedAtAction(nameof(GetTransaccion), new { id = transaccion.Id }, dto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTransaccion(int id, [FromBody] TransaccionDto dto)
    {
        var usuarioId = GetUsuarioId();
        
        var transaccion = await _context.Transacciones
            .FirstOrDefaultAsync(t => t.Id == id && t.UsuarioId == usuarioId);

        if (transaccion == null)
            return NotFound();

        transaccion.Tipo = dto.Tipo;
        transaccion.Monto = dto.Monto;
        transaccion.Categoria = dto.Categoria;
        transaccion.Descripcion = dto.Descripcion;
        transaccion.Fecha = dto.Fecha;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTransaccion(int id)
    {
        var usuarioId = GetUsuarioId();
        
        var transaccion = await _context.Transacciones
            .FirstOrDefaultAsync(t => t.Id == id && t.UsuarioId == usuarioId);

        if (transaccion == null)
            return NotFound();

        _context.Transacciones.Remove(transaccion);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
