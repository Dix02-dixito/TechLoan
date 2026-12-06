using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechLoan.Web.DTOs;
using TechLoan.Web.Models;
using TechLoan.Web.Servicios;
using TechLoan.Web.ViewModels;

namespace TechLoan.Web.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class UsuariosController(UsuariosApiCliente usuariosApiCliente) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index(string? busqueda, int? tipoPersona, bool? activo, int pagina = 1)
        {
            int registrosPorPagina = 10;
            ViewBag.Roles = Enum.GetValues<RolUsuario>();
            var resultado = await usuariosApiCliente.ListarUsuariosPaginadosAsync(busqueda, tipoPersona, activo,
                                                                                  pagina, registrosPorPagina);
            if (resultado == null)
            {
                ViewBag.Error = "No fue posible obtener los usuarios.";
                return View(new UsuariosViewModel());
            }
            var modelo = new UsuariosViewModel
            {
                Usuarios = [.. resultado.Datos.Select(x => new UsuarioListadoItemViewModel
            {
                IdPersona = x.IdPersona,
                Codigo = x.Codigo ?? "—",
                Dni = x.Dni,
                NombreCompleto = $"{x.Nombres} {x.Apellidos}",
                CorreoInstitucional = x.CorreoInstitucional,
                Rol = (RolUsuario)x.TipoPersona,
                Activo = x.Activo,
                TieneCuenta = x.TieneCuenta
            })],
                Busqueda = busqueda,
                TipoSeleccionado = tipoPersona,
                ActivoSeleccionado = activo,
                TotalRegistros = resultado.TotalRegistros,
                PaginaActual = resultado.Pagina,
                RegistrosPorPagina = resultado.RegistrosPorPagina,
                TotalPaginas = resultado.TotalPaginas
            };
            return View(modelo);
        }

        [HttpGet]
        public IActionResult Registrar()
        {
            ViewBag.Roles = new[] { RolUsuario.Estudiante, RolUsuario.Docente };
            return View(new UsuarioRegistroViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registrar(UsuarioRegistroViewModel modelo)
        {
            ViewBag.Roles = new[] { RolUsuario.Estudiante, RolUsuario.Docente };
            if (!ModelState.IsValid)
                return View(modelo);
            var dto = new UsuarioRegistroDto
            {
                Dni = modelo.Dni,
                Nombres = modelo.Nombres.Trim(),
                Apellidos = modelo.Apellidos.Trim(),
                Correo = modelo.Correo.Trim(),
                TipoPersona = (byte)modelo.TipoPersona!.Value,
                Codigo = modelo.Codigo.Trim()
            };
            var (exito, mensaje) = await usuariosApiCliente.RegistrarPersonaPadronAsync(dto);
            if (!exito)
            {
                ModelState.AddModelError("", mensaje);
                return View(modelo);
            }
            TempData["Mensaje"] = mensaje;
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult CrearEncargado()
        {
            return View(new EncargadoRegistroViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CrearEncargado(EncargadoRegistroViewModel modelo)
        {
            if (!ModelState.IsValid)
                return View(modelo);
            var dto = new EncargadoRegistroDto
            {
                Dni = modelo.Dni,
                Nombres = modelo.Nombres.Trim(),
                Apellidos = modelo.Apellidos.Trim(),
                Correo = modelo.Correo.Trim(),
                ContrasenaTemporal = modelo.ContrasenaTemporal
            };
            var (exito, mensaje) = await usuariosApiCliente.CrearEncargadoAsync(dto);
            if (!exito)
            {
                ModelState.AddModelError("", mensaje);
                return View(modelo);
            }
            TempData["Mensaje"] = mensaje;
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var usuario = await usuariosApiCliente.ObtenerUsuarioAsync(id);
            if (usuario == null)
                return NotFound();
            var modelo = new UsuarioEdicionViewModel
            {
                IdPersona = usuario.IdPersona,
                Dni = usuario.Dni,
                Codigo = usuario.Codigo ?? "—",
                Rol = (RolUsuario)usuario.TipoPersona,
                Nombres = usuario.Nombres,
                Apellidos = usuario.Apellidos,
                Correo = usuario.CorreoInstitucional
            };
            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(UsuarioEdicionViewModel modelo)
        {
            if (!ModelState.IsValid)
                return View(modelo);
            var dto = new UsuarioActualizacionDto
            {
                Nombres = modelo.Nombres.Trim(),
                Apellidos = modelo.Apellidos.Trim(),
                Correo = modelo.Correo.Trim()
            };
            var (exito, mensaje) = await usuariosApiCliente.ActualizarUsuarioAsync(modelo.IdPersona, dto);
            if (!exito)
            {
                ModelState.AddModelError("", mensaje);
                return View(modelo);
            }
            TempData["Mensaje"] = mensaje;
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(int id, bool activo)
        {
            var (exito, mensaje) = await usuariosApiCliente.CambiarEstadoUsuarioAsync(id, activo);
            if (exito)
                TempData["Mensaje"] = mensaje;
            else
                TempData["Error"] = mensaje;
            return RedirectToAction(nameof(Index));
        }
    }
}
