
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechLoan.Web.DTOs;
using TechLoan.Web.Servicios;

namespace TechLoan.Web.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class ModelosController(ModelosApiCliente modelosApiCliente) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index(
            string? busqueda,
            int? idCategoria,
            bool? activo,
            int pagina = 1)
        {
            int registrosPorPagina = 10;

            var resultado = await modelosApiCliente.ListarModelosAsync(
                busqueda,
                idCategoria,
                activo == true,
                pagina,
                registrosPorPagina);

            var categorias = await modelosApiCliente.ListarCategoriasAsync();

            ViewBag.Categorias = categorias ?? new List<CategoriaDto>();
            ViewBag.Busqueda = busqueda;
            ViewBag.IdCategoria = idCategoria;
            ViewBag.Activo = activo;
            ViewBag.Error = resultado == null
                ? "No fue posible obtener los modelos."
                : null;

            return View(resultado ?? new ModelosPaginadosDto());
        }

        [HttpGet]
        public async Task<IActionResult> Crear()
        {
            var categorias = await modelosApiCliente.ListarCategoriasAsync();

            if (categorias == null)
            {
                TempData["Error"] = "No fue posible cargar las categorías.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categorias = categorias;
            return View(new ModeloEquipoDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(ModeloEquipoDto modelo)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categorias =
                    await modelosApiCliente.ListarCategoriasAsync()
                    ?? new List<CategoriaDto>();

                return View(modelo);
            }

            modelo.Nombre = modelo.Nombre.Trim();
            modelo.Marca = modelo.Marca.Trim();

            var (exito, mensaje) =
                await modelosApiCliente.RegistrarModeloAsync(modelo);

            if (!exito)
            {
                ModelState.AddModelError("", mensaje);

                ViewBag.Categorias =
                    await modelosApiCliente.ListarCategoriasAsync()
                    ?? new List<CategoriaDto>();

                return View(modelo);
            }

            TempData["Mensaje"] = mensaje;
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var modelo = await modelosApiCliente.ObtenerModeloAsync(id);

            if (modelo == null)
                return NotFound();

            ViewBag.Categorias =
                await modelosApiCliente.ListarCategoriasAsync()
                ?? new List<CategoriaDto>();

            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, ModeloEquipoDto modelo)
        {
            if (id != modelo.IdModelo)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                ViewBag.Categorias =
                    await modelosApiCliente.ListarCategoriasAsync()
                    ?? new List<CategoriaDto>();

                return View(modelo);
            }

            modelo.Nombre = modelo.Nombre.Trim();
            modelo.Marca = modelo.Marca.Trim();

            var (exito, mensaje) =
                await modelosApiCliente.ActualizarModeloAsync(id, modelo);

            if (!exito)
            {
                ModelState.AddModelError("", mensaje);

                ViewBag.Categorias =
                    await modelosApiCliente.ListarCategoriasAsync()
                    ?? new List<CategoriaDto>();

                return View(modelo);
            }

            TempData["Mensaje"] = mensaje;
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(int id, bool activo)
        {
            var (exito, mensaje) =
                await modelosApiCliente.CambiarEstadoModeloAsync(id, activo);

            if (exito)
                TempData["Mensaje"] = mensaje;
            else
                TempData["Error"] = mensaje;

            return RedirectToAction(nameof(Index));
        }
    }
}
