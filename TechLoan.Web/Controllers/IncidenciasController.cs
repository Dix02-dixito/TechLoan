using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechLoan.Web.Servicios;
using TechLoan.Web.ViewModels;

namespace TechLoan.Web.Controllers;

[Authorize(Roles = "Administrador")]
public class IncidenciasController(
    IncidenciasApiCliente incidenciasApiCliente)
    : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(
        string? busqueda,
        byte? estado,
        int pagina = 1,
        int registrosPorPagina = 10)
    {
        if (pagina < 1)
            pagina = 1;

        if (registrosPorPagina < 1 ||
            registrosPorPagina > 50)
            registrosPorPagina = 10;

        if (estado.HasValue &&
            (estado.Value < 1 || estado.Value > 2))
        {
            estado = null;
        }

        if (string.IsNullOrWhiteSpace(busqueda))
            busqueda = null;
        else
            busqueda = busqueda.Trim();

        var modelo = new IncidenciasViewModel
        {
            Busqueda = busqueda,
            Estado = estado,
            Pagina = pagina,
            RegistrosPorPagina = registrosPorPagina
        };

        if (busqueda?.Length > 100)
        {
            modelo.MensajeError =
                "La búsqueda admite hasta 100 caracteres.";

            return View(modelo);
        }

        var resultado = await incidenciasApiCliente
            .ListarIncidenciasPaginadasAsync(
                busqueda,
                estado,
                pagina,
                registrosPorPagina
            );

        if (resultado == null)
        {
            modelo.MensajeError =
                "No se pudo obtener el listado de incidencias.";

            return View(modelo);
        }

        modelo.Incidencias = resultado.Datos;
        modelo.TotalRegistros = resultado.TotalRegistros;
        modelo.TotalPaginas = resultado.TotalPaginas;
        modelo.Pagina = resultado.Pagina;
        modelo.RegistrosPorPagina = resultado.RegistrosPorPagina;

        return View(modelo);
    }

    [HttpGet]
    public async Task<IActionResult> Detalle(int id)
    {
        if (id <= 0)
            return BadRequest();

        var incidencia = await incidenciasApiCliente.ObtenerIncidenciaAsync(id);

        if (incidencia == null)
        {
            TempData["Error"] = "no se pudo obtener la incidencia";

            return RedirectToAction(nameof(Index));
        }

        return View(incidencia);
    }
}