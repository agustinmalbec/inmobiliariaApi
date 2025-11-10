using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

using inmobiliariaApi.Data;
using inmobiliariaApi.Models;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class PagosController : BaseController
{
    private readonly DataContext _context;

    public PagosController(DataContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetPagos()
    {
        try
        {
            var propietarioId = GetPropietarioId();

            var pagos = await _context.Pagos
                .Include(p => p.Contrato)
                .ThenInclude(c => c.Inmueble)
                .Where(p => p.Contrato.Inmueble.PropietarioId == propietarioId)
                .ToListAsync();

            return Ok(pagos);
        }
        catch (Exception ex)
        {
            return Problem(ex.Message);
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetPagoById(int id)
    {
        try
        {
            var pago = await _context.Pagos
                .Include(p => p.Contrato)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pago == null) return NotFound();

            if (!await CheckContrato(pago.ContratoId)) return Forbid();

            return Ok(pago);
        }
        catch (Exception ex)
        {
            return Problem(ex.Message);
        }
    }
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] PagoDto pagoDto)
    {
        try
        {
            if (!await CheckContrato(pagoDto.ContratoId)) return Forbid("No tiene permisos sobre el contrato de este inmueble.");

            var pago = new Pago
            {
                ContratoId = pagoDto.ContratoId,
                Mes = pagoDto.Mes,
                Fecha = pagoDto.Fecha,
                Monto = pagoDto.Monto,
                Detalle = pagoDto.Detalle
            };

            await _context.Pagos.AddAsync(pago);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetPagoById), new { id = pago.Id }, pago);
        }
        catch (DbUpdateException ex)
        {
            return BadRequest(new
            {
                message = "No se pudo crear el pago.",
                error = ex.InnerException?.Message ?? ex.Message
            });
        }
        catch (Exception ex)
        {
            return Problem(ex.Message);
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] PagoDto pagoDto)
    {
        try
        {
            var pagoExistente = await _context.Pagos.FindAsync(id);
            if (pagoExistente == null) return NotFound();

            if (!await CheckContrato(pagoExistente.ContratoId)) return Forbid();

            if (pagoExistente.ContratoId != pagoDto.ContratoId)
            {
                if (!await CheckContrato(pagoDto.ContratoId)) return Forbid("No tiene permisos sobre el nuevo contrato.");
            }

            pagoExistente.ContratoId = pagoDto.ContratoId;
            pagoExistente.Mes = pagoDto.Mes;
            pagoExistente.Fecha = pagoDto.Fecha;
            pagoExistente.Monto = pagoDto.Monto;
            pagoExistente.Detalle = pagoDto.Detalle;

            _context.Pagos.Update(pagoExistente);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        catch (DbUpdateException ex)
        {
            return BadRequest(new
            {
                message = "No se pudo actualizar el pago.",
                error = ex.InnerException?.Message ?? ex.Message
            });
        }
        catch (Exception ex)
        {
            return Problem(ex.Message);
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var pago = await _context.Pagos.FindAsync(id);
            if (pago == null) return NotFound();

            if (!await CheckContrato(pago.ContratoId)) return Forbid();

            _context.Pagos.Remove(pago);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        catch (DbUpdateException ex)
        {
            return BadRequest(new
            {
                message = "No se pudo eliminar el pago.",
                error = ex.InnerException?.Message ?? ex.Message
            });
        }
        catch (Exception ex)
        {
            return Problem(ex.Message);
        }
    }

    private async Task<bool> CheckContrato(int contratoId)
    {
        var propietarioId = GetPropietarioId();

        var contrato = await _context.Contratos
            .Include(c => c.Inmueble)
            .FirstOrDefaultAsync(c => c.Id == contratoId);

        if (contrato == null || contrato.Inmueble == null) return false;

        return contrato.Inmueble.PropietarioId == propietarioId;
    }
}