using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

public abstract class BaseController : ControllerBase
{
    protected int GetPropietarioId()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new Exception("Token inválido o no contiene el ID del usuario.");
        return int.Parse(claim);
    }
}