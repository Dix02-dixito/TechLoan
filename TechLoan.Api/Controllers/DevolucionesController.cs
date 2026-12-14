using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using TechLoan.Api.Datos.Interfaces;




namespace TechLoan.Api.Controllers;


[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Encargado,Administrador")]
public class DevolucionesController (IDevolucionDatos devolucionDatos) : ControllerBase 
{
    [HttpGet]
    public async Task<IActionResult> ListarDevoluciones (
        int pagina = 1,
        int registrosPorPagina = 10)

    {
        if (pagina < 1 || registrosPorPagina < 1 || registrosPorPagina > 50)
        {
            return BadRequest("la pagina debe ser positiva y debe estar entre 1 a 50.");
        }

        var devoluciones = await devolucionDatos.ListarDevolucionesAsync(pagina, registrosPorPagina);
    return Ok(devoluciones);
    }
}
