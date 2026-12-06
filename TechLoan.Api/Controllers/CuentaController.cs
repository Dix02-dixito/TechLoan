using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechLoan.Api.Datos.Interfaces;
using TechLoan.Api.Models;

namespace TechLoan.Api.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CuentaController(ICuentaDatos cuentaDatos, IUsuarioDatos usuarioDatos) : ControllerBase
    {
        [HttpGet("perfil")]
        public async Task<IActionResult> ObtenerPerfil()
        {
            var idPersona = int.Parse(User.FindFirst("IdPersona")!.Value);
            var usuario = await usuarioDatos.ObtenerUsuarioAsync(idPersona);
            if (usuario == null)
                return NotFound(new { mensaje = "No se encontró tu cuenta." });
            return Ok(usuario);
        }

        [HttpPut("contrasena")]
        public async Task<IActionResult> CambiarContrasena([FromBody] CambiarContrasenaDto modelo)
        {
            var idCuenta = int.Parse(User.FindFirst("IdCuenta")!.Value);
            var cuenta = await cuentaDatos.ObtenerCuentaPorIdAsync(idCuenta);
            if (cuenta == null || !BCrypt.Net.BCrypt.Verify(modelo.ContrasenaActual, cuenta.ContrasenaHash))
                return BadRequest(new { mensaje = "La contraseña actual es incorrecta." });
            if (BCrypt.Net.BCrypt.Verify(modelo.ContrasenaNueva, cuenta.ContrasenaHash))
                return BadRequest(new { mensaje = "La contraseña nueva debe ser distinta a la actual." });
            await cuentaDatos.CambiarContrasenaAsync(idCuenta, BCrypt.Net.BCrypt.HashPassword(modelo.ContrasenaNueva));
            return NoContent();
        }
    }
}
