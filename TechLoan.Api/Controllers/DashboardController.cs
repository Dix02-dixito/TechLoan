using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechLoan.Api.Datos.Interfaces;

namespace TechLoan.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Estudiante,Docente")]
    public class DashboardController(
        IDashboardUsuarioDatos dashboardDatos) : ControllerBase
    {
        [HttpGet("usuario")]
        public async Task<IActionResult> ObtenerDashboard()
        {
            var idPersona = User.FindFirst("IdPersona")?.Value;

            if (!int.TryParse(idPersona, out int id))
                return Unauthorized(new
                {
                    mensaje = "No se pudo identificar al usuario autenticado."
                });

            var resultado = await dashboardDatos.ObtenerDashboardAsync(id);

            return Ok(resultado);
        }
    }
}