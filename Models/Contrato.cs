using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace inmobiliariaApi.Models;

public class Contrato
{
    public int Id { get; set; }

    [Required]
    public int InmuebleId { get; set; }

    [ForeignKey(nameof(InmuebleId))]
    public Inmueble? Inmueble { get; set; }

    [Required]
    public DateTime Fecha_desde { get; set; }

    [Required]
    public DateTime Fecha_hasta { get; set; }

    [Required]
    public int Monto { get; set; }

    public bool Vigente { get; set; }

    public List<Pago>? Pagos { get; set; }
}