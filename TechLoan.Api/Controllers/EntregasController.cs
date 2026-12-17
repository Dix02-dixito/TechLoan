using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechLoan.Api.Datos.Interfaces;
using TechLoan.Api.Models;

namespace TechLoan.Api.Controllers;

[Route("api/[controller]")] //Define la ruta base del servicio.
[ApiController] //Identifica el controlador como controlador de una Web API.
[Authorize(Roles = "Encargado,Administrador")]
public class EntregasController(IEntregaDatos entregaDatos) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> ListarPendientes([FromQuery] string? busqueda,
        [FromQuery] int pagina = 1, [FromQuery] int registrosPorPagina = 10)
    {
        if (pagina < 1) pagina = 1;
        if (registrosPorPagina < 1 || registrosPorPagina > 50) registrosPorPagina = 10;
        if (string.IsNullOrWhiteSpace(busqueda)) busqueda = null;
        var resultado = await entregaDatos.ListarPendientesAsync(busqueda?.Trim(), pagina, registrosPorPagina);
        return Ok(resultado);
    }

    [HttpPost("{id:int}/confirmar")]
    public async Task<IActionResult> ConfirmarEntrega(int id, [FromBody] ConfirmarEntregaDto modelo)
    {
        var idEncargado = int.Parse(User.FindFirst("IdCuenta")!.Value); //El encargado sale del token, no del cuerpo.
        modelo.CondicionEntrega = modelo.CondicionEntrega.Trim();
        modelo.AccesoriosEntrega = string.IsNullOrWhiteSpace(modelo.AccesoriosEntrega) ? null : modelo.AccesoriosEntrega.Trim();
        modelo.FotoEntregaUrl = string.IsNullOrWhiteSpace(modelo.FotoEntregaUrl) ? null : modelo.FotoEntregaUrl.Trim();
        var idPrestamo = await entregaDatos.ConfirmarEntregaAsync(id, modelo, idEncargado);
        return StatusCode(StatusCodes.Status201Created,
            new { idPrestamo, mensaje = "La entrega se registró. El préstamo quedó activo." });
    }

    [HttpPost("{id:int}/anular")]
    public async Task<IActionResult> AnularReserva(int id, [FromBody] AnularReservaDto modelo)
    {
        var idEncargado = int.Parse(User.FindFirst("IdCuenta")!.Value);
        await entregaDatos.AnularReservaAsync(id, modelo.Motivo.Trim(), idEncargado);
        return Ok(new { mensaje = "La reserva se anuló y la unidad quedó liberada." });
    }
}
