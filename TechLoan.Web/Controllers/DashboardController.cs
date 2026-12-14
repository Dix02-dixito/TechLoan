using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechLoan.Web.Servicios;

namespace TechLoan.Web.Controllers
{
    [Authorize(Roles = "Estudiante,Docente")]
    public class DashboardController(
        DashboardApiCliente dashboardApiCliente) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var resultado = await dashboardApiCliente.ObtenerDashboardAsync();

            if (resultado == null)
            {
                ViewBag.Mensaje = "No se pudo cargar la información. Intenta nuevamente.";
                return View();
            }

            return View(resultado);
        }
    }
}