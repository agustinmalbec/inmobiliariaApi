using System.ComponentModel.DataAnnotations;

namespace inmobiliariaApi.Models;

public class Propietario
{
    [Required]
    public int Id { get; set; }

    [Required]
    public required string Nombre { get; set; }

    [Required]
    public required string Apellido { get; set; }

    [Required, EmailAddress]
    public required string Email { get; set; }

    [Required, DataType(DataType.Password)]
    public required string Password { get; set; }
}