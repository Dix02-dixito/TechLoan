using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechLoan.Web.DTOs;
using TechLoan.Web.Servicios;
using TechLoan.Web.ViewModels;

namespace TechLoan.Web.Controllers
{
    // Entregas pendientes: solicitudes aprobadas que esperan el recojo.
    [Authorize(Roles = "Encargado,Administrador")]
    public class EntregasController(
        EntregasApiCliente entregasApiCliente,
        RevisionApiCliente revisionApiCliente) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index(string? busqueda, int pagina = 1)
        {
            var resultado = await entregasApiCliente.ListarPendientesAsync(busqueda, pagina, 10);

            ViewBag.Busqueda = busqueda;
            ViewBag.Error = resultado == null
                ? "No fue posible obtener las entregas pendientes."
                : null;

            return View(resultado ?? new EntregasPaginadasDto());
        }

        [HttpGet]
        public async Task<IActionResult> Confirmar(int id)
        {
            var detalle = await revisionApiCliente.ObtenerDetalleAsync(id);

            if (detalle == null)
                return NotFound();

            if (detalle.Estado != 2)
            {
                TempData["Error"] = "La solicitud no está aprobada esperando recojo.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Detalle = detalle;
            return View(new EntregaFormViewModel { IdSolicitud = id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Confirmar(EntregaFormViewModel modelo)
        {
            if (!modelo.ConfirmoIdentidad)
            {
                ModelState.AddModelError(nameof(modelo.ConfirmoIdentidad),
                    "Confirma que verificaste la identidad con el carné institucional.");
            }

            if (ModelState.IsValid)
            {
                modelo.CondicionEntrega = modelo.CondicionEntrega.Trim();

                var (exito, mensaje) = await entregasApiCliente.ConfirmarEntregaAsync(
                    modelo.IdSolicitud, modelo);

                if (exito)
                {
                    TempData["Mensaje"] = mensaje;
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError("", mensaje);
            }

            var detalle = await revisionApiCliente.ObtenerDetalleAsync(modelo.IdSolicitud);

            if (detalle == null)
                return NotFound();

            ViewBag.Detalle = detalle;
            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Anular(int id, string? motivo)
        {
            if (string.IsNullOrWhiteSpace(motivo))
            {
                TempData["Error"] = "Debes escribir el motivo para anular la reserva.";
                return RedirectToAction(nameof(Index));
            }

            var (exito, mensaje) = await entregasApiCliente.AnularReservaAsync(id, motivo.Trim());

            if (exito)
                TempData["Mensaje"] = mensaje;
            else
                TempData["Error"] = mensaje;

            return RedirectToAction(nameof(Index));
        }
    }
}
