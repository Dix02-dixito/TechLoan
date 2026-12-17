using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechLoan.Web.Servicios;
using TechLoan.Web.ViewModels;

namespace TechLoan.Web.Controllers
{
    // Pantalla de inicio del personal: encargado y administrador.
    [Authorize(Roles = "Encargado,Administrador")]
    public class PanelController(DashboardGestionApiCliente dashboardApiCliente) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var modelo = new PanelViewModel();

            if (User.IsInRole("Administrador"))
            {
                var admin = await dashboardApiCliente.ObtenerAdministradorAsync();
                if (admin == null)
                {
                    ViewBag.Error = "No fue posible cargar el panel. Intenta nuevamente.";
                    return View(modelo);
                }

                modelo.EsAdministrador = true;
                modelo.Solicitudes = admin.Solicitudes;
                modelo.EquiposEnInventario = admin.EquiposEnInventario;
                modelo.EquiposEnMantenimiento = admin.EquiposEnMantenimiento;
                modelo.IncidenciasPendientes = admin.IncidenciasPendientes;
                modelo.MasPedidos = admin.MasPedidos;
                modelo.MenosPedidos = admin.MenosPedidos;
                return View(modelo);
            }

            var encargado = await dashboardApiCliente.ObtenerEncargadoAsync();
            if (encargado == null)
                ViewBag.Error = "No fue posible cargar el panel. Intenta nuevamente.";
            else
                modelo.Solicitudes = encargado;

            return View(modelo);
        }
    }
}