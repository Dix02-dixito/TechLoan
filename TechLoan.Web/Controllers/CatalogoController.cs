using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechLoan.Web.Servicios;
using TechLoan.Web.ViewModels;

namespace TechLoan.Web.Controllers
{
    [Authorize(Roles = "Estudiante,Docente")]
    public class CatalogoController(CatalogoApiCliente catalogoApiCliente) : Controller
    {
        public async Task<IActionResult> Index(
            string? busqueda,
            int? idCategoria,
            DateTime? recojo,
            DateTime? limite,
            int pagina = 1)
        {
            var modelo = new CatalogoViewModel
            {
                Busqueda = busqueda,
                IdCategoria = idCategoria,
                Recojo = recojo,
                Limite = limite
            };

            if (recojo.HasValue != limite.HasValue)
            {
                modelo.Mensaje = "Debes seleccionar ambas fechas.";
                return View(modelo);
            }

            var resultado = await catalogoApiCliente.ListarCatalogoAsync(
                busqueda,
                idCategoria,
                recojo,
                limite,
                pagina,
                12);

            if (resultado == null)
            {
                modelo.Mensaje = "No se pudo cargar el catálogo. Verifica tu sesión e intenta nuevamente.";
                return View(modelo);
            }

            modelo.Catalogo = resultado;

            return View(modelo);


        }

        [HttpGet]
        public async Task<IActionResult> Detalle(int id)
        {
            if (id <= 0)
                return RedirectToAction(nameof(Index));

            var modelo = await catalogoApiCliente.ObtenerDetalleAsync(id);

            if (modelo == null)
                return NotFound();

            return View(modelo);
        }


    }
}
