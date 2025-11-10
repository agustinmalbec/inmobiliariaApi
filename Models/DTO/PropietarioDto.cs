using System.ComponentModel.DataAnnotations;

public class PropietarioDto
{
    [Required] public required string Nombre { get; set; }
    [Required] public required string Apellido { get; set; }
    [Required, EmailAddress] public required string Email { get; set; }
    [Required, DataType(DataType.Password)] public required string Password { get; set; }
}

public class PropietarioUpdateDto
{
    public string? Nombre { get; set; }
    public string? Apellido { get; set; }
    public string? Email { get; set; }
}

public class PasswordUpdateDto
{
    [Required]
    public required string PasswordActual { get; set; }

    [Required]
    public required string PasswordNueva { get; set; }
}