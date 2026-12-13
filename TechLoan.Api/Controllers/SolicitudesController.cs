
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TechLoan.Api.Datos.Interfaces;
using TechLoan.Api.Models;

namespace TechLoan.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Estudiante,Docente")]
    public class SolicitudesController(ISolicitudDatos solicitudDatos) : ControllerBase
    {
        private int ObtenerIdPersona()
        {
            return int.Parse(User.FindFirst("IdPersona")!.Value);
        }

        [HttpPost]
        public async Task<IActionResult> RegistrarSolicitud(
            [FromBody] RegistrarSolicitudDto modelo)
        {
            if (modelo.IdModelo <= 0 ||
                string.IsNullOrWhiteSpace(modelo.Motivo) ||
                modelo.Motivo.Trim().Length < 5)
            {
                return BadRequest(new { mensaje = "Completa correctamente los datos de la solicitud." });
            }

            if (modelo.RecojoProgramado < DateTime.Now ||
                modelo.DevolucionLimite <= modelo.RecojoProgramado ||
                modelo.DevolucionLimite > modelo.RecojoProgramado.AddDays(7))
            {
                return BadRequest(new
                {
                    mensaje = "Las fechas no son válidas. El préstamo tiene una duración máxima de 7 días."
                });
            }

            modelo.Motivo = modelo.Motivo.Trim();

            var resultado = await solicitudDatos.RegistrarSolicitudAsync(
                ObtenerIdPersona(), modelo);

            return StatusCode(StatusCodes.Status201Created, new
            {
                resultado.IdSolicitud,
                resultado.CodigoSolicitud,
                mensaje = "Tu solicitud fue registrada correctamente."
            });
        }

        [HttpGet("mis-solicitudes")]
        public async Task<IActionResult> ListarMisSolicitudes(
            [FromQuery] string? busqueda,
            [FromQuery] byte? estado,
            [FromQuery] DateTime? desde,
            [FromQuery] DateTime? hasta,
            [FromQuery] int pagina = 1,
            [FromQuery] int registrosPorPagina = 10)
        {
            if (estado.HasValue && (estado.Value < 1 || estado.Value > 7))
                return BadRequest(new { mensaje = "El estado indicado no es válido." });

            if (desde.HasValue && hasta.HasValue && hasta.Value <= desde.Value)
                return BadRequest(new { mensaje = "El rango de fechas no es válido." });

            if (pagina < 1)
                pagina = 1;

            if (registrosPorPagina < 1 || registrosPorPagina > 50)
                registrosPorPagina = 10;

            if (string.IsNullOrWhiteSpace(busqueda))
                busqueda = null;

            if (busqueda?.Length > 100)
                return BadRequest(new { mensaje = "La búsqueda supera el límite permitido." });

            var resultado = await solicitudDatos.ListarMisSolicitudesAsync(
                ObtenerIdPersona(), busqueda?.Trim(), estado,
                desde, hasta, pagina, registrosPorPagina);

            return Ok(resultado);
        }

        [HttpPut("{id:int}/cancelar")]
        public async Task<IActionResult> CancelarSolicitud(int id)
        {
            if (id <= 0)
                return BadRequest(new { mensaje = "El identificador no es válido." });

            await solicitudDatos.CancelarSolicitudAsync(id, ObtenerIdPersona());

            return Ok(new
            {
                mensaje = "La solicitud fue cancelada correctamente."
            });
        }


        [HttpGet("{id:int}/detalle")]
        public async Task<IActionResult> ObtenerDetalleSolicitud(int id)
        {
            if (id <= 0)
                return BadRequest(new { mensaje = "El identificador no es válido." });

            var detalle = await solicitudDatos.ObtenerDetalleSolicitudAsync(
                id, ObtenerIdPersona());

            if (detalle == null)
                return NotFound(new
                {
                    mensaje = "No se encontró la solicitud o no tienes permiso para consultarla."
                });

            return Ok(detalle);
        }

    }
}
