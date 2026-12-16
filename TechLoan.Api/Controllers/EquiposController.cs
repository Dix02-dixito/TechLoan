using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechLoan.Api.Datos.Interfaces;
using TechLoan.Api.Models;

namespace TechLoan.Api.Controllers;

[Route("api/[controller]")] //Define la ruta base del servicio.
[ApiController] //Identifica el controlador como controlador de una Web API.
[Authorize(Roles = "Encargado,Administrador")]
public class EquiposController(IEquipoDatos equipoDatos) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> ListarEquipos([FromQuery] string? busqueda, [FromQuery] int? idCategoria,
        [FromQuery] string? estadoActual, [FromQuery] int pagina = 1, [FromQuery] int registrosPorPagina = 10)
    {
        if (pagina < 1) pagina = 1;
        if (registrosPorPagina < 1 || registrosPorPagina > 50) registrosPorPagina = 10;
        if (string.IsNullOrWhiteSpace(busqueda)) busqueda = null;
        var resultado = await equipoDatos.ListarEquiposAsync(busqueda?.Trim(), idCategoria, estadoActual, pagina, registrosPorPagina);
        return Ok(resultado);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerEquipo(int id)
    {
        var equipo = await equipoDatos.ObtenerEquipoAsync(id);
        if (equipo == null)
            return NotFound(new { mensaje = "No se encontró la unidad solicitada." });
        return Ok(equipo);
    }

    [HttpPost]
    public async Task<IActionResult> RegistrarEquipo([FromBody] EquipoRegistroDto modelo)
    {
        var idEquipo = await equipoDatos.RegistrarEquipoAsync(modelo);
        return CreatedAtAction(nameof(ObtenerEquipo), new { id = idEquipo },
            new { idEquipo, mensaje = "La unidad se registró correctamente." });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> ActualizarEquipo(int id, [FromBody] EquipoActualizacionDto modelo)
    {
        await equipoDatos.ActualizarEquipoAsync(id, modelo);
        return NoContent();
    }

    [HttpPut("{id:int}/estado-tecnico")]
    public async Task<IActionResult> CambiarEstadoTecnico(int id,
        [FromBody] EquipoEstadoDto modelo)
    {
        await equipoDatos.CambiarEstadoTecnicoAsync(id, modelo.EstadoTecnico);
        return NoContent();
    }
}