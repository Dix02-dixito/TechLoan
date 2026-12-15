using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechLoan.Api.Datos.Interfaces;
using TechLoan.Api.Models;

namespace TechLoan.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Administrador")]
    public class ModelosController(IModeloDatos modeloDatos) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> ListarModelos(
            [FromQuery] string? busqueda,
            [FromQuery] int? idCategoria,
            [FromQuery] bool soloActivos = false,
            [FromQuery] int pagina = 1,
            [FromQuery] int registrosPorPagina = 10)
        {
            if (pagina < 1) pagina = 1;
            if (registrosPorPagina < 1 || registrosPorPagina > 50)
                registrosPorPagina = 10;

            if (string.IsNullOrWhiteSpace(busqueda))
                busqueda = null;

            var resultado = await modeloDatos.ListarModelosAsync(
                busqueda?.Trim(), idCategoria, soloActivos,
                pagina, registrosPorPagina);

            return Ok(resultado);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> ObtenerModelo(int id)
        {
            if (id <= 0)
                return BadRequest(new { mensaje = "El identificador no es válido." });

            var modelo = await modeloDatos.ObtenerModeloAsync(id);

            if (modelo == null)
                return NotFound(new { mensaje = "No se encontró el modelo solicitado." });

            return Ok(modelo);
        }

        [HttpPost]
        public async Task<IActionResult> RegistrarModelo([FromBody] ModeloEquipoDto modelo)
        {
            if (modelo.IdCategoria <= 0 ||
                string.IsNullOrWhiteSpace(modelo.Nombre) ||
                string.IsNullOrWhiteSpace(modelo.Marca))
            {
                return BadRequest(new
                {
                    mensaje = "La categoría, el nombre y la marca son obligatorios."
                });
            }

            if (modelo.Nombre.Trim().Length > 100 ||
                modelo.Marca.Trim().Length > 50 ||
                (modelo.FotoUrl?.Length ?? 0) > 300 ||
                (modelo.Accesorios?.Length ?? 0) > 300)
            {
                return BadRequest(new { mensaje = "Uno o más campos superan el límite permitido." });
            }

            var id = await modeloDatos.RegistrarModeloAsync(modelo);

            return StatusCode(StatusCodes.Status201Created, new
            {
                idModelo = id,
                mensaje = "El modelo se registró correctamente."
            });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> ActualizarModelo(
            int id, [FromBody] ModeloEquipoDto modelo)
        {
            if (id <= 0 || modelo.IdCategoria <= 0 ||
                string.IsNullOrWhiteSpace(modelo.Nombre) ||
                string.IsNullOrWhiteSpace(modelo.Marca))
            {
                return BadRequest(new { mensaje = "Los datos del modelo son inválidos." });
            }

            if (modelo.Nombre.Trim().Length > 100 ||
                modelo.Marca.Trim().Length > 50 ||
                (modelo.FotoUrl?.Length ?? 0) > 300 ||
                (modelo.Accesorios?.Length ?? 0) > 300)
            {
                return BadRequest(new { mensaje = "Uno o más campos superan el límite permitido." });
            }

            await modeloDatos.ActualizarModeloAsync(id, modelo);

            return NoContent();
        }

        [HttpPut("{id:int}/estado")]
        public async Task<IActionResult> CambiarEstadoModelo(
            int id, [FromBody] ModeloEquipoDto modelo)
        {
            if (id <= 0)
                return BadRequest(new { mensaje = "El identificador no es válido." });

            await modeloDatos.CambiarEstadoModeloAsync(id, modelo.Activo);

            return NoContent();
        }
    }
}