using System.ComponentModel.DataAnnotations;

public class LoginDto
{
    [Required, EmailAddress]
    public required string Email { get; set; }

    [Required, DataType(DataType.Password)]
    public required string Clave { get; set; }
}