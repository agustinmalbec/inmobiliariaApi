using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

using inmobiliariaApi.Data;
using inmobiliariaApi.Models;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class ContratosController : BaseController
{
    private readonly DataContext _context;

    public ContratosController(DataContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetContratos()
    {
        try
        {
            var propietarioId = GetPropietarioId();

            var inmueblesPropietario = _context.Inmuebles
                .Where(i => i.PropietarioId == propietarioId)
                .Select(i => i.Id);

            var contratos = await _context.Contratos
                .Include(c => c.Inmueble)
                .Where(c => inmueblesPropietario.Contains(c.InmuebleId))
                .ToListAsync();

            return Ok(contratos);
        }
        catch (Exception ex)
        {
            return Problem(ex.Message);
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetContratoById(int id)
    {
        try
        {
            var contrato = await _context.Contratos
                .Include(c => c.Pagos)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (contrato == null) return NotFound();

            if (!await CheckInmueble(contrato.InmuebleId)) return Forbid();

            return Ok(contrato);
        }
        catch (Exception ex)
        {
            return Problem(ex.Message);
        }
    }

    [HttpGet("inmueble/{inmuebleId}")]
    public async Task<IActionResult> GetContratosByInmueble(int inmuebleId)
    {
        try
        {
            if (!await CheckInmueble(inmuebleId)) return Forbid("No tiene permisos sobre este inmueble.");

            var contratos = await _context.Contratos
                                    .Where(c => c.InmuebleId == inmuebleId)
                                    .Include(c => c.Pagos)
                                    .ToListAsync();

            return Ok(contratos);
        }
        catch (Exception ex)
        {
            return Problem(ex.Message);
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ContratoDto contratoDto)
    {
        try
        {
            var inmueble = await _context.Inmuebles.FindAsync(contratoDto.InmuebleId);
            if (inmueble == null) return BadRequest("El inmueble no existe.");

            if (!await CheckInmueble(contratoDto.InmuebleId)) return Forbid("No tiene permisos sobre este inmueble.");

            var contrato = new Contrato
            {
                InmuebleId = contratoDto.InmuebleId,
                Fecha_desde = contratoDto.Fecha_desde,
                Fecha_hasta = contratoDto.Fecha_hasta,
                Monto = contratoDto.Monto,
                Vigente = true
            };

            await _context.Contratos.AddAsync(contrato);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetContratoById), new { id = contrato.Id }, contrato);
        }
        catch (DbUpdateException ex)
        {
            return BadRequest(new
            {
                message = "No se pudo crear el contrato.",
                error = ex.InnerException?.Message ?? ex.Message
            });
        }
        catch (Exception ex)
        {
            return Problem(ex.Message);
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] ContratoDto contratoDto)
    {
        try
        {
            var contratoExistente = await _context.Contratos.FindAsync(id);
            if (contratoExistente == null)
            {
                return NotFound();
            }

            if (!await CheckInmueble(contratoExistente.InmuebleId))
            {
                return Forbid();
            }

            if (contratoExistente.InmuebleId != contratoDto.InmuebleId)
            {
                if (!await CheckInmueble(contratoDto.InmuebleId)) return Forbid("No tiene permisos sobre el nuevo inmueble.");
            }

            contratoExistente.InmuebleId = contratoDto.InmuebleId;
            contratoExistente.Fecha_desde = contratoDto.Fecha_desde;
            contratoExistente.Fecha_hasta = contratoDto.Fecha_hasta;
            contratoExistente.Monto = contratoDto.Monto;

            _context.Contratos.Update(contratoExistente);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        catch (DbUpdateException ex)
        {
            return BadRequest(new
            {
                message = "No se pudo actualizar el contrato.",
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
            var contrato = await _context.Contratos.FindAsync(id);
            if (contrato == null) return NotFound();

            if (!await CheckInmueble(contrato.InmuebleId)) return Forbid();

            _context.Contratos.Remove(contrato);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        catch (DbUpdateException ex)
        {
            return BadRequest(new
            {
                message = "No se pudo eliminar el contrato.",
                error = ex.InnerException?.Message ?? ex.Message
            });
        }
        catch (Exception ex)
        {
            return Problem(ex.Message);
        }
    }

    [HttpPatch("{id}/vigente")]
    public async Task<IActionResult> SetVigente(int id, [FromBody] ContratoVigenteDto dto)
    {
        try
        {
            var contrato = await _context.Contratos.FindAsync(id);
            if (contrato == null) return NotFound();

            if (!await CheckInmueble(contrato.InmuebleId)) return Forbid();

            contrato.Vigente = dto.Vigente;
            _context.Contratos.Update(contrato);
            await _context.SaveChangesAsync();

            return Ok(contrato);
        }
        catch (DbUpdateException ex)
        {
            return BadRequest(new
            {
                message = "No se pudo modificar vigencia.",
                error = ex.InnerException?.Message ?? ex.Message
            });
        }
        catch (Exception ex)
        {
            return Problem(ex.Message);
        }
    }

    private async Task<bool> CheckInmueble(int inmuebleId)
    {
        var propietarioId = GetPropietarioId();
        var inmueble = await _context.Inmuebles.FindAsync(inmuebleId);
        if (inmueble == null) return false;
        return inmueble.PropietarioId == propietarioId;
    }
}