using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechLoan.Web.DTOs;
using TechLoan.Web.Servicios;

namespace TechLoan.Web.Controllers
{
    // Solicitudes por revisar: aprobar (asignando unidad) o rechazar (con motivo).
    [Authorize(Roles = "Encargado,Administrador")]
    public class RevisionSolicitudesController(RevisionApiCliente revisionApiCliente) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index(string? busqueda, byte? estado, int pagina = 1)
        {
            // Al entrar por primera vez mostramos lo que está por revisar.
            // Si el usuario elige "Todos", el parámetro llega vacío y no se filtra.
            if (!Request.Query.ContainsKey("estado"))
                estado = 1;

            var resultado = await revisionApiCliente.ListarSolicitudesAsync(
                busqueda, estado, pagina, 10);

            ViewBag.Busqueda = busqueda;
            ViewBag.Estado = estado;
            ViewBag.Error = resultado == null
                ? "No fue posible obtener las solicitudes."
                : null;

            return View(resultado ?? new RevisionPaginadaDto());
        }

        [HttpGet]
        public async Task<IActionResult> Revisar(int id)
        {
            var detalle = await revisionApiCliente.ObtenerDetalleAsync(id);

            if (detalle == null)
                return NotFound();

            // Solo tiene sentido buscar unidades si todavía está en revisión.
            ViewBag.Unidades = detalle.Estado == 1
                ? await revisionApiCliente.ListarUnidadesDisponiblesAsync(id)
                    ?? new List<UnidadDisponibleDto>()
                : new List<UnidadDisponibleDto>();

            return View(detalle);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Aprobar(int id, int idEquipo, string? lugarRecojo)
        {
            if (idEquipo <= 0 || string.IsNullOrWhiteSpace(lugarRecojo))
            {
                TempData["Error"] = "Selecciona la unidad e indica el lugar de recojo.";
                return RedirectToAction(nameof(Revisar), new { id });
            }

            var (exito, mensaje) = await revisionApiCliente.AprobarAsync(id, idEquipo, lugarRecojo.Trim());

            if (!exito)
            {
                TempData["Error"] = mensaje;
                return RedirectToAction(nameof(Revisar), new { id });
            }

            TempData["Mensaje"] = mensaje;
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Rechazar(int id, string? motivo)
        {
            if (string.IsNullOrWhiteSpace(motivo))
            {
                TempData["Error"] = "Debes escribir el motivo del rechazo.";
                return RedirectToAction(nameof(Revisar), new { id });
            }

            var (exito, mensaje) = await revisionApiCliente.RechazarAsync(id, motivo.Trim());

            if (!exito)
            {
                TempData["Error"] = mensaje;
                return RedirectToAction(nameof(Revisar), new { id });
            }

            TempData["Mensaje"] = mensaje;
            return RedirectToAction(nameof(Index));
        }
    }
}
