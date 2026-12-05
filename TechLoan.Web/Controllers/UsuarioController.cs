using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
    }
}
