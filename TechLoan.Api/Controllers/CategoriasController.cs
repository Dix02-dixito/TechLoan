using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using TechLoan.Api.Datos.Interfaces;
using TechLoan.Api.Models;

namespace TechLoan.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CategoriasController(ICategoriaDatos categoriaDatos) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> ListarCategorias([FromQuery] bool soloActivas = true)
        {
            var resultado = await categoriaDatos.ListarCategoriasAsync(soloActivas);
            return Ok(resultado);
        }

        [HttpPost]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> RegistrarCategoria([FromBody] CategoriaDto modelo)
        {
            if (string.IsNullOrWhiteSpace(modelo.Nombre))
                return BadRequest(new { mensaje = "El nombre de la categoría es obligatorio." });

            if (modelo.Nombre.Trim().Length > 50)
                return BadRequest(new { mensaje = "El nombre no puede superar los 50 caracteres." });

            var id = await categoriaDatos.RegistrarCategoriaAsync(modelo.Nombre.Trim());

            return StatusCode(StatusCodes.Status201Created, new
            {
                idCategoria = id,
                mensaje = "La categoría se registró correctamente."
            });
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> ActualizarCategoria(int id, [FromBody] CategoriaDto modelo)
        {
            if (id <= 0 || string.IsNullOrWhiteSpace(modelo.Nombre))
                return BadRequest(new { mensaje = "Los datos de la categoría son inválidos." });

            if (modelo.Nombre.Trim().Length > 50)
                return BadRequest(new { mensaje = "El nombre no puede superar los 50 caracteres." });

            await categoriaDatos.ActualizarCategoriaAsync(id, modelo.Nombre.Trim());

            return NoContent();
        }

        [HttpPut("{id:int}/estado")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> CambiarEstadoCategoria(int id, [FromBody] CategoriaDto modelo)
        {
            if (id <= 0)
                return BadRequest(new { mensaje = "El identificador no es válido." });

            await categoriaDatos.CambiarEstadoCategoriaAsync(id, modelo.Activa);

            return NoContent();
        }
    }
}
