using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechLoan.Web.DTOs;
using TechLoan.Web.Servicios;
using TechLoan.Web.ViewModels;

namespace TechLoan.Web.Controllers
{
    // Mantenimiento de unidades físicas (ej. PRO-003). Según el documento es del Administrador.
    [Authorize(Roles = "Administrador")]
    public class EquiposController(
        EquiposApiCliente equiposApiCliente,
        ModelosApiCliente modelosApiCliente) : Controller
    {
        // estadoActual permite enlaces desde el dashboard: /Equipos?estadoActual=En mantenimiento
        [HttpGet]
        public async Task<IActionResult> Index(
            string? busqueda,
            int? idCategoria,
            string? estadoActual,
            int pagina = 1)
        {
            var resultado = await equiposApiCliente.ListarEquiposAsync(
                busqueda, idCategoria, estadoActual, pagina, 10);

            ViewBag.Categorias = await modelosApiCliente.ListarCategoriasAsync()
                                 ?? new List<CategoriaDto>();
            ViewBag.Busqueda = busqueda;
            ViewBag.IdCategoria = idCategoria;
            ViewBag.EstadoActual = estadoActual;
            ViewBag.Error = resultado == null
                ? "No fue posible obtener las unidades."
                : null;

            return View(resultado ?? new EquiposPaginadosDto());
        }

        [HttpGet]
        public async Task<IActionResult> Crear()
        {
            await CargarModelosAsync(null);
            return View(new EquipoFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(EquipoFormViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                await CargarModelosAsync(null);
                return View(modelo);
            }

            modelo.CodigoInventario = modelo.CodigoInventario.Trim().ToUpperInvariant();
            modelo.Ubicacion = modelo.Ubicacion.Trim();

            var (exito, mensaje) = await equiposApiCliente.RegistrarEquipoAsync(modelo);

            if (!exito)
            {
                ModelState.AddModelError("", mensaje);
                await CargarModelosAsync(null);
                return View(modelo);
            }

            TempData["Mensaje"] = mensaje;
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var equipo = await equiposApiCliente.ObtenerEquipoAsync(id);

            if (equipo == null)
                return NotFound();

            await CargarModelosAsync(equipo);
            ViewBag.EstadoActual = equipo.EstadoActual;
            ViewBag.CodigoSoloLectura = true;


            return View(new EquipoFormViewModel
            {
                IdEquipo = equipo.IdEquipo,
                IdModelo = equipo.IdModelo,
                CodigoInventario = equipo.CodigoInventario,
                Ubicacion = equipo.Ubicacion
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, EquipoFormViewModel modelo)
        {
            if (id != modelo.IdEquipo)
                return BadRequest();

            if (!ModelState.IsValid)
                return await VolverAEditarAsync(id, modelo);

            modelo.CodigoInventario = modelo.CodigoInventario.Trim().ToUpperInvariant();
            modelo.Ubicacion = modelo.Ubicacion.Trim();

            var (exito, mensaje) = await equiposApiCliente.ActualizarEquipoAsync(id, modelo);

            if (!exito)
            {
                ModelState.AddModelError("", mensaje);
                return await VolverAEditarAsync(id, modelo);
            }

            TempData["Mensaje"] = mensaje;
            return RedirectToAction(nameof(Index));
        }

        // estado: 1 = Operativo, 2 = En mantenimiento, 3 = Dado de baja
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstadoTecnico(int id, byte estado)
        {
            if (estado < 1 || estado > 3)
                return BadRequest();

            var (exito, mensaje) = await equiposApiCliente.CambiarEstadoTecnicoAsync(id, estado);

            if (exito)
                TempData["Mensaje"] = mensaje;
            else
                TempData["Error"] = mensaje;

            return RedirectToAction(nameof(Index));
        }

        private async Task<IActionResult> VolverAEditarAsync(int id, EquipoFormViewModel modelo)
        {
            var equipo = await equiposApiCliente.ObtenerEquipoAsync(id);
            await CargarModelosAsync(equipo);
            ViewBag.EstadoActual = equipo?.EstadoActual;
            ViewBag.CodigoSoloLectura = true;
            return View(modelo);
        }

        // Llena el combo con los modelos activos. Si la unidad pertenece a un modelo
        // desactivado, se agrega para que no desaparezca del combo al editar.
        private async Task CargarModelosAsync(EquipoDetalleDto? actual)
        {
            var resultado = await modelosApiCliente.ListarModelosAsync(null, null, true, 1, 50);
            var modelos = resultado?.Datos ?? [];

            if (actual != null && modelos.All(m => m.IdModelo != actual.IdModelo))
            {
                modelos.Add(new ModeloEquipoDto
                {
                    IdModelo = actual.IdModelo,
                    Nombre = actual.Modelo,
                    Marca = actual.Marca
                });
            }

            ViewBag.Modelos = modelos;
        }
    }
}
