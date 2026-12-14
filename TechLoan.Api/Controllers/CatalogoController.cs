using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechLoan.Api.Datos.Interfaces;

namespace TechLoan.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CatalogoController(ICatalogoDatos catalogoDatos) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> ListarCatalogo(
            [FromQuery] string? busqueda,
            [FromQuery] int? idCategoria,
            [FromQuery] DateTime? recojo,
            [FromQuery] DateTime? limite,
            [FromQuery] int pagina = 1,
            [FromQuery] int registrosPorPagina = 12)
        {
            if (pagina < 1)
                pagina = 1;

            if (registrosPorPagina < 1 || registrosPorPagina > 50)
                registrosPorPagina = 12;

            if (idCategoria.HasValue && idCategoria.Value <= 0)
                return BadRequest(new { mensaje = "La categoría no es válida." });

            if (string.IsNullOrWhiteSpace(busqueda))
                busqueda = null;

            if (busqueda?.Length > 100)
                return BadRequest(new { mensaje = "La búsqueda supera el límite permitido." });

            if (recojo.HasValue != limite.HasValue)
                return BadRequest(new { mensaje = "Debes indicar ambas fechas." });

            if (recojo.HasValue &&
                (recojo.Value < DateTime.Now ||
                 limite.Value <= recojo.Value ||
                 limite.Value > recojo.Value.AddDays(7)))
            {
                return BadRequest(new
                {
                    mensaje = "Las fechas no son válidas. El préstamo debe durar como máximo 7 días."
                });
            }

            var resultado = await catalogoDatos.ListarCatalogoAsync(
                busqueda?.Trim(),
                idCategoria,
                recojo,
                limite,
                pagina,
                registrosPorPagina);

            return Ok(resultado);
        }

        [HttpGet("{idModelo:int}/disponibilidad")]
        public async Task<IActionResult> ConsultarDisponibilidad(
            int idModelo,
            [FromQuery] DateTime recojo,
            [FromQuery] DateTime limite)
        {
            if (idModelo <= 0)
                return BadRequest(new { mensaje = "El modelo no es válido." });

            if (recojo < DateTime.Now ||
                limite <= recojo ||
                limite > recojo.AddDays(7))
            {
                return BadRequest(new
                {
                    mensaje = "Las fechas no son válidas. El préstamo debe durar como máximo 7 días."
                });
            }

            var disponibles = await catalogoDatos.ConsultarDisponibilidadAsync(
                idModelo, recojo, limite);

            return Ok(new
            {
                idModelo,
                recojo,
                limite,
                unidadesDisponibles = disponibles,
                disponible = disponibles > 0
            });
        }


        [HttpGet("{idModelo:int}")]
        public async Task<IActionResult> ObtenerDetalle(int idModelo)
        {
            if (idModelo <= 0)
                return BadRequest(new { mensaje = "El modelo no es válido." });

            var modelo = await catalogoDatos.ObtenerModeloAsync(idModelo);

            if (modelo == null || !modelo.Activo)
                return NotFound(new { mensaje = "No se encontró el modelo." });

            return Ok(modelo);
        }
    }
}