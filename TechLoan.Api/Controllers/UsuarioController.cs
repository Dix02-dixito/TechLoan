using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechLoan.Api.Datos.Interfaces;

namespace TechLoan.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Administrador")]
    public class UsuariosController(IUsuarioDatos usuarioDatos) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> ListarUsuarios([FromQuery] string? busqueda, [FromQuery] int? tipoPersona,
            [FromQuery] bool? activo, [FromQuery] int pagina = 1, [FromQuery] int registrosPorPagina = 10)
        {
            if (pagina < 1) pagina = 1;
            if (registrosPorPagina < 1 || registrosPorPagina > 50) registrosPorPagina = 10;
            if (string.IsNullOrWhiteSpace(busqueda)) busqueda = null;
            var resultado = await usuarioDatos.ListarUsuariosAsync(busqueda?.Trim(), tipoPersona, activo,
                                                                   pagina, registrosPorPagina);
            return Ok(resultado);
        }
    }
}
