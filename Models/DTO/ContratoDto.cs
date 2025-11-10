using System.ComponentModel.DataAnnotations;

public class ContratoDto
{
    [Required]
    public int InmuebleId { get; set; }
    [Required]
    public DateTime Fecha_desde { get; set; }
    [Required]
    public DateTime Fecha_hasta { get; set; }
    [Required]
    public int Monto { get; set; }
}

public class ContratoVigenteDto
{
    public bool Vigente { get; set; }
}