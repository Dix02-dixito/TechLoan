using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechLoan.Api.Datos.Interfaces;
using TechLoan.Api.Models;

namespace TechLoan.Api.Controllers;

[Route("api/revision-solicitudes")] //Define la ruta base del servicio.
[ApiController] //Identifica el controlador como controlador de una Web API.
[Authorize(Roles = "Encargado,Administrador")]
public class RevisionSolicitudesController(IRevisionSolicitudDatos revisionDatos) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> ListarSolicitudes([FromQuery] string? busqueda, [FromQuery] byte? estado,
        [FromQuery] int pagina = 1, [FromQuery] int registrosPorPagina = 10)
    {
        if (pagina < 1) pagina = 1;
        if (registrosPorPagina < 1 || registrosPorPagina > 50) registrosPorPagina = 10;
        if (string.IsNullOrWhiteSpace(busqueda)) busqueda = null;
        var resultado = await revisionDatos.ListarSolicitudesAsync(busqueda?.Trim(), estado, pagina, registrosPorPagina);
        return Ok(resultado);
    }

    [HttpGet("{id:int}/unidades-disponibles")]
    public async Task<IActionResult> ListarUnidadesDisponibles(int id)
    {
        var unidades = await revisionDatos.ListarUnidadesDisponiblesAsync(id);
        return Ok(unidades);
    }

    [HttpPost("{id:int}/aprobar")]
    public async Task<IActionResult> AprobarSolicitud(int id, [FromBody] AprobarSolicitudDto modelo)
    {
        var idEncargado = int.Parse(User.FindFirst("IdCuenta")!.Value); //El encargado sale del token, no del cuerpo.
        await revisionDatos.AprobarSolicitudAsync(id, modelo, idEncargado);
        return Ok(new { mensaje = "La solicitud se aprobó y la unidad quedó asignada." });
    }

    [HttpPost("{id:int}/rechazar")]
    public async Task<IActionResult> RechazarSolicitud(int id, [FromBody] RechazarSolicitudDto modelo)
    {
        var idEncargado = int.Parse(User.FindFirst("IdCuenta")!.Value);
        await revisionDatos.RechazarSolicitudAsync(id, modelo.Motivo.Trim(), idEncargado);
        return Ok(new { mensaje = "La solicitud se rechazó." });
    }

    [HttpGet("{id:int}/detalle")]
    public async Task<IActionResult> ObtenerDetalle(int id)
    {
        var detalle = await revisionDatos.ObtenerDetalleAsync(id);
        if (detalle == null)
            return NotFound(new { mensaje = "No se encontró la solicitud." });
        return Ok(detalle);
    }
}