using System.ComponentModel.DataAnnotations;

public class InmuebleDto
{
    [Required]
    public required string Direccion { get; set; }
    [Required]
    public required string Tipo { get; set; }
    [Required]
    public required string Uso { get; set; }
    [Required]
    public required int Ambientes { get; set; }
    [Required]
    public required int Superficie { get; set; }

    public double? Latitud { get; set; }
    public double? Longitud { get; set; }
    public bool Disponible { get; set; } = false;

    public IFormFile? ImagenFile { get; set; }
}

public class InmuebleUpdateDto
{
    public string? Direccion { get; set; }
    public string? Tipo { get; set; }
    public string? Uso { get; set; }
    public int? Ambientes { get; set; }
    public int? Superficie { get; set; }

    public double? Latitud { get; set; }
    public double? Longitud { get; set; }
    public IFormFile? ImagenFile { get; set; }
}

public class DisponibleDto
{
    public bool Disponible { get; set; }
}