using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace inmobiliariaApi.Models;

public class Inmueble
{
    public int Id { get; set; }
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
    public string? Imagen { get; set; }
    public bool Disponible { get; set; } = false;
    [Required]
    public required int PropietarioId { get; set; }
    [ForeignKey(nameof(PropietarioId))]
    public Propietario? Propietario { get; set; }
    public List<Contrato>? Contratos { get; set; }
}