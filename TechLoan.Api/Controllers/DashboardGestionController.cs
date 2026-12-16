using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechLoan.Api.Datos.Interfaces;

namespace TechLoan.Api.Controllers;

[Route("api/dashboard-gestion")] //Define la ruta base del servicio.
[ApiController] //Identifica el controlador como controlador de una Web API.
public class DashboardGestionController(IDashboardGestionDatos dashboardDatos) : ControllerBase
{
    [HttpGet("encargado")]
    [Authorize(Roles = "Encargado,Administrador")]
    public async Task<IActionResult> ObtenerDashboardEncargado()
    {
        var resultado = await dashboardDatos.ObtenerDashboardEncargadoAsync();
        return Ok(resultado);
    }

    [HttpGet("administrador")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> ObtenerDashboardAdministrador()
    {
        var resultado = await dashboardDatos.ObtenerDashboardAdministradorAsync();
        return Ok(resultado);
    }
}