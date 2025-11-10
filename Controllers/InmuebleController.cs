using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

using inmobiliariaApi.Data;
using inmobiliariaApi.Models;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class InmueblesController : BaseController
{
    private readonly DataContext _context;
    private readonly IWebHostEnvironment _env;

    public InmueblesController(DataContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }
    [HttpGet]
    public async Task<IActionResult> GetInmuebles()
    {
        try
        {
            var propietarioId = GetPropietarioId();

            var inmuebles = await _context.Inmuebles
                .Include(i => i.Propietario)
                .Where(i => i.PropietarioId == propietarioId)
                .ToListAsync();

            return Ok(inmuebles);
        }
        catch (Exception ex)
        {
            return Problem(ex.Message);
        }
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetInmuebleById(int id)
    {
        try
        {
            var propietarioId = GetPropietarioId();
            var inmueble = await _context.Inmuebles
                .Include(i => i.Contratos)
                .ThenInclude(c => c.Pagos)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (inmueble == null) return NotFound();

            if (inmueble.PropietarioId != propietarioId) return Forbid();

            return Ok(inmueble);
        }
        catch (Exception ex)
        {
            return Problem(ex.Message);
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromForm] InmuebleDto inmuebleDto)
    {
        try
        {
            var inmueble = new Inmueble
            {
                Direccion = inmuebleDto.Direccion,
                Tipo = inmuebleDto.Tipo,
                Uso = inmuebleDto.Uso,
                Ambientes = inmuebleDto.Ambientes,
                Superficie = inmuebleDto.Superficie,
                Latitud = inmuebleDto.Latitud,
                Longitud = inmuebleDto.Longitud,
                Disponible = inmuebleDto.Disponible,
                PropietarioId = GetPropietarioId()
            };

            if (inmuebleDto.ImagenFile != null)
            {
                inmueble.Imagen = await GuardarImagen(inmuebleDto.ImagenFile);
            }

            await _context.Inmuebles.AddAsync(inmueble);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetInmuebleById), new { id = inmueble.Id }, inmueble);
        }
        catch (DbUpdateException ex)
        {
            return BadRequest(new
            {
                message = "No se pudo crear el inmueble.",
                error = ex.InnerException?.Message ?? ex.Message
            });
        }
        catch (Exception ex)
        {
            return Problem(ex.Message);
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromForm] InmuebleUpdateDto inmuebleDto)
    {
        try
        {
            var propietarioId = GetPropietarioId();
            var inmuebleExistente = await _context.Inmuebles.FindAsync(id);

            if (inmuebleExistente == null) return NotFound("Inmueble no encontrado.");
            if (inmuebleExistente.PropietarioId != propietarioId) return Forbid();

            if (!string.IsNullOrEmpty(inmuebleDto.Direccion)) inmuebleExistente.Direccion = inmuebleDto.Direccion;
            if (!string.IsNullOrEmpty(inmuebleDto.Tipo)) inmuebleExistente.Tipo = inmuebleDto.Tipo;
            if (!string.IsNullOrEmpty(inmuebleDto.Uso)) inmuebleExistente.Uso = inmuebleDto.Uso;

            if (inmuebleDto.Ambientes.HasValue) inmuebleExistente.Ambientes = inmuebleDto.Ambientes.Value;
            if (inmuebleDto.Superficie.HasValue) inmuebleExistente.Superficie = inmuebleDto.Superficie.Value;
            if (inmuebleDto.Latitud.HasValue) inmuebleExistente.Latitud = inmuebleDto.Latitud.Value;
            if (inmuebleDto.Longitud.HasValue) inmuebleExistente.Longitud = inmuebleDto.Longitud.Value;

            if (inmuebleDto.ImagenFile != null)
            {
                if (!string.IsNullOrEmpty(inmuebleExistente.Imagen)) BorrarImagen(inmuebleExistente.Imagen);
                inmuebleExistente.Imagen = await GuardarImagen(inmuebleDto.ImagenFile);
            }

            _context.Inmuebles.Update(inmuebleExistente);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        catch (DbUpdateException ex)
        {
            return BadRequest(new
            {
                message = "No se pudo actualizar el inmueble.",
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
            var propietarioId = GetPropietarioId();
            var inmueble = await _context.Inmuebles.FindAsync(id);

            if (inmueble == null) return NotFound();

            if (inmueble.PropietarioId != propietarioId) return Forbid();

            if (!string.IsNullOrEmpty(inmueble.Imagen)) BorrarImagen(inmueble.Imagen);

            _context.Inmuebles.Remove(inmueble);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        catch (DbUpdateException ex)
        {
            return BadRequest(new
            {
                message = "No se pudo eliminar el inmueble.",
                error = ex.InnerException?.Message ?? ex.Message
            });
        }
        catch (Exception ex)
        {
            return Problem(ex.Message);
        }
    }
    [HttpPatch("{id}/disponible")]
    public async Task<IActionResult> SeteDisponible(int id, [FromBody] DisponibleDto dto)
    {
        try
        {
            var propietarioId = GetPropietarioId();
            var inmueble = await _context.Inmuebles.FindAsync(id);

            if (inmueble == null) return NotFound();

            if (inmueble.PropietarioId != propietarioId) return Forbid();

            inmueble.Disponible = dto.Disponible;
            _context.Inmuebles.Update(inmueble);
            await _context.SaveChangesAsync();

            return Ok(inmueble);
        }
        catch (DbUpdateException ex)
        {
            return BadRequest(new
            {
                message = "No se pudo cambiar estado disponible.",
                error = ex.InnerException?.Message ?? ex.Message
            });
        }
        catch (Exception ex)
        {
            return Problem(ex.Message);
        }
    }

    private async Task<string> GuardarImagen(IFormFile imagenFile)
    {
        var uploadsDir = Path.Combine(_env.WebRootPath, "Uploads");

        if (!Directory.Exists(uploadsDir)) Directory.CreateDirectory(uploadsDir);

        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imagenFile.FileName);
        var filePath = Path.Combine(uploadsDir, fileName);

        using (FileStream stream = new(filePath, FileMode.Create)) await imagenFile.CopyToAsync(stream);

        return Path.Combine("/Uploads", fileName);
    }

    private void BorrarImagen(string rutaImagen)
    {
        if (string.IsNullOrEmpty(rutaImagen)) return;

        var path = Path.Combine(_env.WebRootPath, rutaImagen.TrimStart('/'));

        if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
    }
}