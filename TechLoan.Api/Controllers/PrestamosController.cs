using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechLoan.Api.Datos.Interfaces;

namespace TechLoan.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Estudiante,Docente")]
    public class PrestamosController(IPrestamoDatos prestamoDatos) : ControllerBase
    {
        [HttpGet("mis-prestamos")]
        public async Task<IActionResult> ListarMisPrestamos()
        {
            var idPersona = User.FindFirst("IdPersona")?.Value;

            if (!int.TryParse(idPersona, out int id))
            {
                return Unauthorized(new
                {
                    mensaje = "No se pudo identificar al usuario autenticado."
                });
            }

            var resultado = await prestamoDatos.ListarMisPrestamosAsync(id);

            return Ok(resultado);
        }
    }
}
