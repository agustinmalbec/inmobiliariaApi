using System.ComponentModel.DataAnnotations;

public class PagoDto
{
    [Required]
    public required int ContratoId { get; set; }
    [Required]
    public required int Mes { get; set; }
    [Required]
    public required DateTime Fecha { get; set; }
    [Required]
    public required int Monto { get; set; }
    [Required]
    public required string Detalle { get; set; }
}