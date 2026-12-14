using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechLoan.Web.Servicios;
using TechLoan.Web.ViewModels;

namespace TechLoan.Web.Controllers
{
    [Authorize(Roles = "Estudiante,Docente")]
    public class HistorialController(
        SolicitudesApiCliente solicitudesApiCliente,
        PrestamosApiCliente prestamosApiCliente) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var modelo = new HistorialViewModel();

            // Cargar todas las solicitudes del usuario.
            try
            {
                var primeraPagina =
                    await solicitudesApiCliente.ListarMisSolicitudesAsync(
                        null, null, null, null, 1, 50);

                if (primeraPagina != null)
                {
                    modelo.Solicitudes.AddRange(primeraPagina.Datos);

                    for (int pagina = 2;
                         pagina <= primeraPagina.TotalPaginas;
                         pagina++)
                    {
                        var resultado =
                            await solicitudesApiCliente.ListarMisSolicitudesAsync(
                                null, null, null, null, pagina, 50);

                        if (resultado != null)
                            modelo.Solicitudes.AddRange(resultado.Datos);
                    }
                }
            }
            catch (HttpRequestException)
            {
                TempData["ErrorSolicitudes"] =
                    "No se pudieron cargar las solicitudes.";
            }

            // Cargar los préstamos del usuario.
            try
            {
                modelo.Prestamos =
                    await prestamosApiCliente.ListarMisPrestamosAsync();
            }
            catch (HttpRequestException)
            {
                TempData["ErrorPrestamos"] =
                    "No se pudieron cargar los préstamos.";
            }

            return View(modelo);
        }
    }
}
