using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechLoan.Web.DTOs;
using TechLoan.Web.Servicios;
using TechLoan.Web.ViewModels;

namespace TechLoan.Web.Controllers;

[Authorize(Roles = "Encargado,Administrador")]
public class DevolucionesController(
    DevolucionesApiCliente devolucionesApiCliente)
    : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(
        string? busqueda,
        bool soloVencidos = false,
        int pagina = 1,
        int registrosPorPagina = 10)
    {
        if (pagina < 1)
            pagina = 1;

        if (registrosPorPagina < 1 ||
            registrosPorPagina > 50)
            registrosPorPagina = 10;

        if (string.IsNullOrWhiteSpace(busqueda))
            busqueda = null;
        else
            busqueda = busqueda.Trim();

        var modelo = new DevolucionesViewModel
        {
            Busqueda = busqueda,
            SoloVencidos = soloVencidos,
            Pagina = pagina,
            RegistrosPorPagina = registrosPorPagina
        };

        if (busqueda?.Length > 100)
        {
            modelo.MensajeError =
                "maximo de 100 caracteres";

            return View(modelo);
        }

        var resultado = await devolucionesApiCliente
            .ListarDevolucionesPaginadasAsync(
                busqueda,
                soloVencidos,
                pagina,
                registrosPorPagina
            );

        if (resultado == null)
        {
            modelo.MensajeError =
                "no se pudo obtener la lista de devoluciones";

            return View(modelo);
        }

        modelo.Devoluciones = resultado.Datos;
        modelo.TotalRegistros = resultado.TotalRegistros;
        modelo.TotalPaginas = resultado.TotalPaginas;
        modelo.Pagina = resultado.Pagina;
        modelo.RegistrosPorPagina = resultado.RegistrosPorPagina;

        return View(modelo);
    }


    private async Task<bool?> EstaPendienteAsync(
    int idSolicitud)
    {
        var resultado = await devolucionesApiCliente
            .ListarDevolucionesPaginadasAsync(
                $"SP{idSolicitud:D7}",
                false,
                1,
                10
            );

        if (resultado == null)
        {
            return null;
        }

        return resultado.Datos.Any(
            d => d.IdSolicitud == idSolicitud
        );
    }

    [HttpGet]
    public async Task<IActionResult> Recibir(int id)
    {
        if (id <= 0)
        {
            return BadRequest();
        }

        var pendiente = await EstaPendienteAsync(id);

        if (pendiente == null)
        {
            TempData["Error"] =
                "No se pudo comprobar el estado del préstamo.";

            return RedirectToAction(nameof(Index));
        }

        if (pendiente == false)
        {
            TempData["Error"] =
                "La solicitud no tiene un préstamo pendiente.";

            return RedirectToAction(nameof(Index));
        }

        var entrega = await devolucionesApiCliente
            .ObtenerEntregaAsync(id);

        if (entrega == null)
        {
            TempData["Error"] =
                "No se pudo obtener la información de entrega.";

            return RedirectToAction(nameof(Index));
        }

        var modelo = new DevolucionRegistroViewModel
        {
            IdSolicitud = id,
            Entrega = entrega
        };

        return View(modelo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Recibir(
    DevolucionRegistroViewModel modelo)
    {
        if (modelo.IdSolicitud <= 0)
        {
            return BadRequest();
        }

        var pendiente = await EstaPendienteAsync(
            modelo.IdSolicitud);

        if (pendiente != true)
        {
            TempData["Error"] = pendiente == null
                ? "No se pudo comprobar el estado del préstamo."
                : "La solicitud no tiene un préstamo pendiente.";

            return RedirectToAction(nameof(Index));
        }

        modelo.Entrega = await devolucionesApiCliente
            .ObtenerEntregaAsync(modelo.IdSolicitud);

        if (modelo.Entrega == null)
        {
            TempData["Error"] =
                "No se pudo recuperar la entrega.";

            return RedirectToAction(nameof(Index));
        }

        if (modelo.DanoAfectaFuncionamiento &&
            !modelo.DanoNuevo)
        {
            ModelState.AddModelError(
                nameof(modelo.DanoAfectaFuncionamiento),
                "Debe indicar que existe un daño nuevo."
            );
        }

        if (modelo.Foto != null)
        {
            if (!modelo.DanoNuevo &&
                !modelo.AccesorioFaltante)
            {
                ModelState.AddModelError(
                    nameof(modelo.Foto),
                    "La fotografía requiere un daño o accesorio faltante."
                );
            }

            if (modelo.Foto.Length > 5 * 1024 * 1024)
            {
                ModelState.AddModelError(
                    nameof(modelo.Foto),
                    "La fotografía no debe superar los 5 MB."
                );
            }

            var extension = Path.GetExtension(
                modelo.Foto.FileName
            ).ToLowerInvariant();

            string[] permitidas = { ".jpg", ".jpeg", ".png" };

            if (!permitidas.Contains(extension))
            {
                ModelState.AddModelError(
                    nameof(modelo.Foto),
                    "Solo se permiten imágenes JPG, JPEG y PNG."
                );
            }
        }

        if (!ModelState.IsValid)
        {
            return View(modelo);
        }

        string? fotoUrl = null;

        if (modelo.Foto != null)
        {
            var resultadoFoto = await devolucionesApiCliente
                .SubirFotoAsync(modelo.Foto);

            if (!resultadoFoto.Exito)
            {
                modelo.MensajeError = resultadoFoto.Mensaje;

                return View(modelo);
            }

            fotoUrl = resultadoFoto.FotoUrl;
        }

        var devolucion = new DevolucionRegistroDto
        {
            AccesoriosRecibidos =
                modelo.AccesoriosRecibidos.Trim(),

            CondicionDevolucion =
                modelo.CondicionDevolucion.Trim(),

            DanoNuevo = modelo.DanoNuevo,

            AccesorioFaltante = modelo.AccesorioFaltante,

            DanoAfectaFuncionamiento =
                modelo.DanoAfectaFuncionamiento,

            Observacion = modelo.Observacion?.Trim(),

            FotoUrl = fotoUrl
        };

        var resultado = await devolucionesApiCliente
            .ConfirmarDevolucionAsync(
                modelo.IdSolicitud,
                devolucion
            );

        if (!resultado.Exito)
        {
            modelo.MensajeError = resultado.Mensaje;

            return View(modelo);
        }

        TempData["Exito"] = resultado.Mensaje;

        return RedirectToAction(nameof(Index));
    }



}