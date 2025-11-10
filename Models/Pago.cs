using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace inmobiliariaApi.Models;

public class Pago
{
    public int Id { get; set; }

    [Required]
    public required int ContratoId { get; set; }

    [ForeignKey(nameof(ContratoId))]
    public Contrato? Contrato { get; set; }

    [Required]
    public required int Mes { get; set; }

    [Required]
    public required DateTime Fecha { get; set; }

    [Required]
    public required int Monto { get; set; }

    [Required]
    public required string Detalle { get; set; }
}