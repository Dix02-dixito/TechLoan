using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Text.Json;
using TechLoan.Web.DTOs;
using TechLoan.Web.Servicios;

namespace TechLoan.Web.Controllers
{
    [Authorize(Roles = "Estudiante,Docente")]
    public class SolicitudesController(
        SolicitudesApiCliente solicitudesApiCliente) : Controller
    {
        public async Task<IActionResult> Index(
            string? busqueda,
            byte? estado,
            DateTime? desde,
            DateTime? hasta,
            int pagina = 1)
        {
            var modelo = new SolicitudesPaginadasDto();

            try
            {
                modelo = await solicitudesApiCliente.ListarMisSolicitudesAsync(
                    busqueda, estado, desde, hasta, pagina, 10)
                    ?? new SolicitudesPaginadasDto();
            }
            catch (HttpRequestException)
            {
                TempData["Error"] = "No se pudo conectar con el servicio de solicitudes.";
            }

            ViewBag.Busqueda = busqueda;
            ViewBag.Estado = estado;
            ViewBag.Desde = desde;
            ViewBag.Hasta = hasta;

            return View(modelo);
        }


        [HttpGet]
        public IActionResult Crear(
            int idModelo,
            DateTime? recojo,
            DateTime? limite)
        {
            if (idModelo <= 0)
                return RedirectToAction("Index", "Catalogo");

            // Si el usuario viene del catálogo con fechas,
            // conservamos ese periodo.
            var fechaRecojo = recojo ?? DateTime.Now.AddHours(1);
            var fechaDevolucion = limite ?? DateTime.Now.AddDays(1);

            var modelo = new RegistrarSolicitudDto
            {
                IdModelo = idModelo,
                RecojoProgramado = fechaRecojo,
                DevolucionLimite = fechaDevolucion
            };

            return View(modelo);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(RegistrarSolicitudDto modelo)
        {
            if (modelo.RecojoProgramado < DateTime.Now ||
                modelo.DevolucionLimite <= modelo.RecojoProgramado ||
                modelo.DevolucionLimite > modelo.RecojoProgramado.AddDays(7))
            {
                ModelState.AddModelError("DevolucionLimite",
                    "Las fechas no son válidas. El préstamo tiene una duración máxima de 7 días.");
            }

            if (!ModelState.IsValid)
                return View(modelo);

            try
            {
                using var respuesta =
                    await solicitudesApiCliente.RegistrarSolicitudAsync(modelo);

                if (respuesta.IsSuccessStatusCode)
                {
                    TempData["Mensaje"] =
                        "Tu solicitud fue registrada correctamente.";

                    return RedirectToAction(nameof(Index));
                }

                var contenido = await respuesta.Content.ReadAsStringAsync();

                using var documento = JsonDocument.Parse(contenido);

                var mensaje = documento.RootElement.TryGetProperty(
                    "mensaje", out var propiedad)
                    ? propiedad.GetString()
                    : "No se pudo registrar la solicitud.";

                ModelState.AddModelError(string.Empty, mensaje ?? "No se pudo registrar la solicitud.");
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError(string.Empty,
                    "No se pudo conectar con el servicio de solicitudes.");
            }
            catch (JsonException)
            {
                ModelState.AddModelError(string.Empty,
                    "Ocurrió un error al procesar la respuesta del servidor.");
            }

            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancelar(int id)
        {
            if (id <= 0)
                return BadRequest();

            try
            {
                using var respuesta =
                    await solicitudesApiCliente.CancelarSolicitudAsync(id);

                if (respuesta.IsSuccessStatusCode)
                    TempData["Mensaje"] = "La solicitud fue cancelada correctamente.";
                else
                    TempData["Error"] = "No se pudo cancelar la solicitud.";
            }
            catch (HttpRequestException)
            {
                TempData["Error"] = "No se pudo conectar con el servicio.";
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Detalle(int id)
        {
            if (id <= 0)
                return RedirectToAction(nameof(Index));

            try
            {
                var detalle =
                    await solicitudesApiCliente.ObtenerDetalleSolicitudAsync(id);

                if (detalle == null)
                    return NotFound();

                return View(detalle);
            }
            catch (HttpRequestException)
            {
                TempData["Error"] = "No se pudo cargar el detalle de la solicitud.";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
