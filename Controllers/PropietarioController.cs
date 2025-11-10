using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

using inmobiliariaApi.Data;
using inmobiliariaApi.Models;

[Route("api/[controller]")]
[ApiController]
public class PropietariosController : BaseController
{
    private readonly DataContext _context;
    private readonly IConfiguration _configuration;

    public PropietariosController(DataContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto login)
    {
        var propietario = await _context.Propietarios.FirstOrDefaultAsync(u => u.Email == login.Email);

        string hashed = Convert.ToBase64String(KeyDerivation.Pbkdf2(
                password: login.Clave,
                salt: Encoding.ASCII.GetBytes(_configuration["Salt"]),
                prf: KeyDerivationPrf.HMACSHA1,
                iterationCount: 1000,
                numBytesRequested: 256 / 8));

        if (propietario == null || propietario.Password != hashed) return Unauthorized("Email o contraseña incorrectos.");

        var token = CreateToken(propietario);

        return Ok(new { token });
    }

    private string CreateToken(Propietario propietario)
    {
        var key = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(_configuration["Jwt:Key"]));

        var claims = new List<Claim>
        {
        new(ClaimTypes.NameIdentifier, propietario.Id.ToString()),
        new(ClaimTypes.Email, propietario.Email),
        new(ClaimTypes.Name, propietario.Nombre),
        };

        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var tokenDescription = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddDays(7),
            Issuer = _configuration["Jwt:Issuer"],
            Audience = _configuration["Jwt:Audience"],
            SigningCredentials = credentials
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescription);

        return tokenHandler.WriteToken(token);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] PropietarioDto propietarioDto)
    {
        if (propietarioDto == null) return BadRequest("Datos de propietario inválidos.");
        try
        {
            var propietario = new Propietario
            {
                Nombre = propietarioDto.Nombre,
                Apellido = propietarioDto.Apellido,
                Email = propietarioDto.Email,
                Password = propietarioDto.Password
            };

            string hashed = Convert.ToBase64String(KeyDerivation.Pbkdf2(
                            password: propietario.Password,
                            salt: Encoding.ASCII.GetBytes(_configuration["Salt"]),
                            prf: KeyDerivationPrf.HMACSHA1,
                            iterationCount: 1000,
                            numBytesRequested: 256 / 8));
            propietario.Password = hashed;

            await _context.Propietarios.AddAsync(propietario);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetPropietarioById), new { id = propietario.Id }, propietario);
        }
        catch (DbUpdateException ex)
        {
            return BadRequest(new
            {
                message = "No se pudo crear el propietario.",
                error = ex.InnerException?.Message ?? ex.Message
            });
        }
        catch (Exception ex)
        {
            return Problem(ex.Message);
        }
    }

    [HttpGet("{id}")]
    [Authorize]
    public async Task<IActionResult> GetPropietarioById(int id)
    {
        var propietario = await _context.Propietarios.FindAsync(id);
        if (propietario == null)
        {
            return NotFound();
        }
        return Ok(propietario);
    }

    [HttpPut("{id}")]
    [Authorize]
    public async Task<IActionResult> Update(int id, [FromBody] PropietarioUpdateDto propietarioDto)
    {
        var propietarioExistente = await _context.Propietarios.FindAsync(id);
        if (propietarioExistente == null) return NotFound("Propietario no encontrado.");

        if (!string.IsNullOrEmpty(propietarioDto.Nombre)) propietarioExistente.Nombre = propietarioDto.Nombre;
        if (!string.IsNullOrEmpty(propietarioDto.Apellido)) propietarioExistente.Apellido = propietarioDto.Apellido;
        if (!string.IsNullOrEmpty(propietarioDto.Email)) propietarioExistente.Email = propietarioDto.Email;

        try
        {
            _context.Update(propietarioExistente);
            await _context.SaveChangesAsync();
            return NoContent();
        }
        catch (DbUpdateException ex)
        {
            return BadRequest(new
            {
                message = "No se pudo actualizar el propietario.",
                error = ex.InnerException?.Message ?? ex.Message
            });
        }
        catch (Exception ex)
        {
            return Problem(ex.Message);
        }
    }

    [HttpPost("password")]
    [Authorize]
    public async Task<IActionResult> UpdatePassword([FromBody] PasswordUpdateDto passwordDto)
    {
        try
        {
            var propietarioId = GetPropietarioId();
            var propietarioExistente = await _context.Propietarios.FindAsync(propietarioId);

            if (propietarioExistente == null) return NotFound("Usuario no encontrado.");

            string hashedActual = Convert.ToBase64String(KeyDerivation.Pbkdf2(
                password: passwordDto.PasswordActual,
                salt: Encoding.ASCII.GetBytes(_configuration["Salt"]),
                prf: KeyDerivationPrf.HMACSHA1,
                iterationCount: 1000,
                numBytesRequested: 256 / 8));

            if (propietarioExistente.Password != hashedActual) return Unauthorized("La contraseña actual es incorrecta.");

            string hashedNuevo = Convert.ToBase64String(KeyDerivation.Pbkdf2(
                password: passwordDto.PasswordNueva,
                salt: Encoding.ASCII.GetBytes(_configuration["Salt"]),
                prf: KeyDerivationPrf.HMACSHA1,
                iterationCount: 1000,
                numBytesRequested: 256 / 8));

            propietarioExistente.Password = hashedNuevo;

            _context.Update(propietarioExistente);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        catch (DbUpdateException ex)
        {
            return BadRequest(new
            {
                message = "No se pudo actualizar la contraseña.",
                error = ex.InnerException?.Message ?? ex.Message
            });
        }
        catch (Exception ex)
        {
            return Problem(ex.Message);
        }
    }

    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var propietario = await _context.Propietarios.FindAsync(id);
            if (propietario == null)
            {
                return NotFound("Propietario no encontrado.");
            }

            _context.Propietarios.Remove(propietario);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        catch (DbUpdateException ex)
        {
            return BadRequest(new
            {
                message = "No se pudo eliminar el propietario.",
                error = ex.InnerException?.Message ?? ex.Message
            });
        }
        catch (Exception ex)
        {
            return Problem(ex.Message);
        }
    }
}