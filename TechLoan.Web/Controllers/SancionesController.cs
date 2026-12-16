using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechLoan.Web.DTOs;
using TechLoan.Web.Servicios;
using TechLoan.Web.ViewModels;

namespace TechLoan.Web.Controllers;

[Authorize(Roles = "Administrador")]
public class SancionesController(SancionesApiCliente sancionesApiCliente, IncidenciasApiCliente incidenciasApiCliente) : Controller
{

    [HttpGet]
    public async Task<IActionResult> Index(string? busqueda, byte? estado, int pagina = 1, int registrosPorPagina = 10)
    {
        if (pagina < 1)
            pagina = 1;

        if (registrosPorPagina < 1 || registrosPorPagina > 50)
            registrosPorPagina = 10;

        if (estado.HasValue && (estado.Value < 1 || estado.Value > 3))
            estado = null;

        if (string.IsNullOrWhiteSpace(busqueda))
            busqueda = null;
        else
            busqueda = busqueda.Trim();

        var modelo = new SancionesViewModel
        {
            Busqueda = busqueda,
            Estado = estado,
            Pagina = pagina,
            RegistrosPorPagina = registrosPorPagina
        };

        if (busqueda?.Length > 100)
        {
            modelo.MensajeError = "la busqueda admite hasta 100 caracteres";

            return View(modelo);
        }

        var resultado = await sancionesApiCliente.ListarSancionesAsync(busqueda, estado, pagina, registrosPorPagina);

        if (resultado == null)
        {
            modelo.MensajeError = "no se pudo obtener el listado de sanciones";

            return View(modelo);
        }

        modelo.Sanciones = resultado.Datos;
        modelo.TotalRegistros = resultado.TotalRegistros;
        modelo.TotalPaginas = resultado.TotalPaginas;
        modelo.Pagina = resultado.Pagina;
        modelo.RegistrosPorPagina = resultado.RegistrosPorPagina;

        return View(modelo);
    }


    [HttpGet]
    public async Task<IActionResult> Registrar(int id)
    {
        if (id <= 0)
            return BadRequest();

        var incidencia = await incidenciasApiCliente.ObtenerIncidenciaAsync(id);

        if (incidencia == null)
        {
            TempData["Error"] = "no se pudo obtener la incidencia";

            return RedirectToAction("Index", "Incidencias");
        }

        if (incidencia.Estado != 1 || incidencia.Sanciones.Count > 0)
        {
            TempData["Error"] = "la incidencia ya fue revisada o tiene una sancion registrada";

            return RedirectToAction("Detalle", "Incidencias", new { id });
        }

        var modelo = new SancionRegistroViewModel
        {
            IdIncidencia = incidencia.IdIncidencia,
            Incidencia = incidencia
        };

        return View(modelo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Registrar(SancionRegistroViewModel modelo)
    {
        if (modelo.IdIncidencia <= 0)
            return BadRequest();

        var incidencia = await incidenciasApiCliente.ObtenerIncidenciaAsync(modelo.IdIncidencia);

        if (incidencia == null)
        {
            TempData["Error"] = "no se pudo obtener la incidencia";

            return RedirectToAction("Index", "Incidencias");
        }

        if (incidencia.Estado != 1 || incidencia.Sanciones.Count > 0)
        {
            TempData["Error"] = "la incidencia ya fue revisada o tiene una sancion registrada";

            return RedirectToAction("Detalle", "Incidencias", new { id = modelo.IdIncidencia });
        }

        modelo.Incidencia = incidencia;

        if (modelo.Tipo == 2 && (!modelo.Dias.HasValue || modelo.Dias.Value <= 0))
        {
            ModelState.AddModelError(nameof(modelo.Dias), "debe ingresar la cantidad de dias de restriccion");
        }

        if (modelo.Tipo == 1)
        {
            modelo.Dias = null;
            ModelState.Remove(nameof(modelo.Dias));
        }

        if (!ModelState.IsValid)
        {
            return View(modelo);
        }

        var sancion = new SancionRegistroDto
        {
            IdIncidencia = modelo.IdIncidencia,
            Tipo = modelo.Tipo!.Value,
            Motivo = modelo.Motivo.Trim(),
            Dias = modelo.Dias
        };

        var resultado = await sancionesApiCliente.RegistrarSancionAsync(sancion);

        if (!resultado.Exito)
        {
            modelo.MensajeError = resultado.Mensaje;

            return View(modelo);
        }

        TempData["Exito"] = resultado.Mensaje;

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Detalle(int id)
    {
        if (id <= 0)
        {
            TempData["Error"] = "el identificador de la sancion es invalido";
            return RedirectToAction(nameof(Index));
        }

        var sancion = await sancionesApiCliente.ObtenerSancionAsync(id);

        if (sancion == null)
        {
            TempData["Error"] = "no se pudo obtener la sancion";
            return RedirectToAction(nameof(Index));
        }

        return View(sancion);
    }

    [HttpGet]
    public async Task<IActionResult> Anular(int id)
    {
        if (id <= 0)
        {
            TempData["Error"] = "el identificador de la sancion es invalido";
            return RedirectToAction(nameof(Index));
        }

        var sancion = await sancionesApiCliente.ObtenerSancionAsync(id);

        if (sancion == null)
        {
            TempData["Error"] = "no se pudo obtener la sancion";
            return RedirectToAction(nameof(Index));
        }

        if (sancion.EstadoSancion == 3)
        {
            TempData["Error"] = "la sancion ya se encuentra anulada";
            return RedirectToAction(nameof(Detalle), new { id });
        }

        var modelo = new SancionAnulacionViewModel
        {
            IdSancion = sancion.IdSancion,
            Sancion = sancion
        };

        return View(modelo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Anular(SancionAnulacionViewModel modelo)
    {
        if (modelo.IdSancion <= 0)
        {
            TempData["Error"] = "el identificador de la sancion es invalido";
            return RedirectToAction(nameof(Index));
        }

        var sancion = await sancionesApiCliente.ObtenerSancionAsync(modelo.IdSancion);

        if (sancion == null)
        {
            TempData["Error"] = "no se pudo obtener la sancion";
            return RedirectToAction(nameof(Index));
        }

        if (sancion.EstadoSancion == 3)
        {
            TempData["Error"] = "la sancion ya se encuentra anulada";
            return RedirectToAction(nameof(Detalle), new { id = modelo.IdSancion });
        }

        modelo.Sancion = sancion;

        if (!ModelState.IsValid)
        {
            return View(modelo);
        }

        var datos = new SancionAnulacionDto
        {
            Motivo = modelo.Motivo.Trim()
        };

        var resultado = await sancionesApiCliente.AnularSancionAsync(modelo.IdSancion, datos);

        if (!resultado.Exito)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje);
            return View(modelo);
        }

        TempData["Exito"] = resultado.Mensaje;

        return RedirectToAction(nameof(Detalle), new { id = modelo.IdSancion });
    }

}