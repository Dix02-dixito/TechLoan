using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechLoan.Api.Datos.Interfaces;
using TechLoan.Api.Models;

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

        [HttpPost("padron")]
        public async Task<IActionResult> RegistrarPersonaPadron([FromBody] UsuarioRegistroDto modelo)
        {
            var idPersona = await usuarioDatos.RegistrarPersonaPadronAsync(modelo);
            return StatusCode(StatusCodes.Status201Created,
                new { idPersona, mensaje = "La persona se registró en el padrón correctamente." });
        }

        [HttpPost("encargados")]
        public async Task<IActionResult> CrearEncargado([FromBody] EncargadoRegistroDto modelo)
        {
            var hash = BCrypt.Net.BCrypt.HashPassword(modelo.ContrasenaTemporal);
            var (idPersona, idCuenta) = await usuarioDatos.CrearEncargadoAsync(modelo, hash);
            return StatusCode(StatusCodes.Status201Created, new
            {
                idPersona,
                idCuenta,
                mensaje = "El encargado se creó correctamente. Deberá cambiar su contraseña al ingresar."
            });
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> ObtenerUsuario(int id)
        {
            var usuario = await usuarioDatos.ObtenerUsuarioAsync(id);
            if (usuario == null)
                return NotFound(new { mensaje = "No se encontró el usuario solicitado." });
            return Ok(usuario);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> ActualizarUsuario(int id, [FromBody] UsuarioActualizacionDto modelo)
        {
            await usuarioDatos.ActualizarUsuarioAsync(id, modelo);
            return NoContent();
        }

        [HttpPut("{id:int}/estado")]
        public async Task<IActionResult> CambiarEstadoUsuario(int id, [FromBody] CambioEstadoDto modelo)
        {
            // Evita que el administrador se bloquee a sí mismo
            var idPersonaActual = User.FindFirst("IdPersona")?.Value;
            if (!modelo.Activo && idPersonaActual == id.ToString())
                return BadRequest(new { mensaje = "No puedes desactivar tu propia cuenta." });
            await usuarioDatos.CambiarEstadoUsuarioAsync(id, modelo.Activo);
            return NoContent();
        }
    }
}
