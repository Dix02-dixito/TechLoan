using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechLoan.Web.Servicios;

namespace TechLoan.Web.Controllers
{
    [Authorize(Roles = "Estudiante,Docente")]
    public class PrestamosController(PrestamosApiCliente prestamosApiCliente) : Controller
    {
        public async Task<IActionResult> Index()
        {
            try
            {
                var prestamos = await prestamosApiCliente.ListarMisPrestamosAsync();

                return View(prestamos);
            }
            catch (HttpRequestException)
            {
                TempData["Error"] = "No se pudo conectar con el servicio de préstamos.";

                return View(new List<DTOs.PrestamoListadoDto>());
            }
        }
    }
}
