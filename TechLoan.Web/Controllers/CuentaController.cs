using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TechLoan.Web.DTOs;
using TechLoan.Web.Servicios;
using TechLoan.Web.ViewModels;

namespace TechLoan.Web.Controllers
{
    public class CuentaController(AuthApiCliente authApiCliente) : Controller
    {
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");
            ViewBag.ReturnUrl = returnUrl;
            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel modelo, string? returnUrl = null)
        {
            if (!ModelState.IsValid)
                return View(modelo);

            var dto = new LoginDto { Correo = modelo.Correo, Contrasena = modelo.Contrasena };
            var (respuesta, mensaje) = await authApiCliente.LoginAsync(dto);
            if (respuesta == null)
            {
                ModelState.AddModelError("", mensaje ?? "No fue posible iniciar sesión.");
                return View(modelo);
            }

            // El token de la Api se guarda dentro de la cookie de sesión para usarlo en las siguientes llamadas
            var claims = new List<Claim>
        {
            new(ClaimTypes.Name, respuesta.NombreCompleto),
            new(ClaimTypes.Role, respuesta.Rol),
            new("IdCuenta", respuesta.IdCuenta.ToString()),
            new("IdPersona", respuesta.IdPersona.ToString()),
            new("DebeCambiarContrasena", respuesta.DebeCambiarContrasena.ToString()),
            new("Token", respuesta.Token)
        };
            var identidad = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identidad),
                new AuthenticationProperties { ExpiresUtc = respuesta.ExpiraEn });

            // Pendiente (Fase 4): si DebeCambiarContrasena es true, enviar a cambiar la contraseña
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CerrarSesion()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Login));
        }

        [HttpGet] public IActionResult AccesoDenegado() => View();

        [HttpGet]
        public IActionResult Registro()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");
            return View(new RegistroViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registro(RegistroViewModel modelo)
        {
            if (!ModelState.IsValid)
                return View(modelo);
            var dto = new RegistroValidarDto { Codigo = modelo.Codigo.Trim(), Correo = modelo.Correo.Trim() };
            var (exito, mensaje) = await authApiCliente.ValidarRegistroAsync(dto);
            if (!exito)
            {
                ModelState.AddModelError("", mensaje);
                return View(modelo);
            }
            ViewBag.Aviso = mensaje;
            return View("ConfirmarRegistro", new RegistroConfirmarViewModel { Codigo = dto.Codigo, Correo = dto.Correo });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarRegistro(RegistroConfirmarViewModel modelo)
        {
            if (!ModelState.IsValid)
                return View(modelo);
            var dto = new RegistroConfirmarDto
            {
                Codigo = modelo.Codigo,
                Correo = modelo.Correo,
                CodigoVerificacion = modelo.CodigoVerificacion.Trim(),
                Contrasena = modelo.Contrasena
            };
            var (exito, mensaje) = await authApiCliente.ConfirmarRegistroAsync(dto);
            if (!exito)
            {
                ModelState.AddModelError("", mensaje);
                return View(modelo);
            }
            TempData["Mensaje"] = mensaje;
            return RedirectToAction(nameof(Login));
        }

        // El código vence a los 60 segundos: permite pedir uno nuevo sin volver al paso 1
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReenviarCodigo(RegistroConfirmarViewModel modelo)
        {
            ModelState.Clear();
            var dto = new RegistroValidarDto { Codigo = modelo.Codigo, Correo = modelo.Correo };
            var (exito, mensaje) = await authApiCliente.ValidarRegistroAsync(dto);
            if (exito)
                ViewBag.Aviso = "Te enviamos un código nuevo. El anterior ya no sirve. " + mensaje;
            else
                ModelState.AddModelError("", mensaje);
            return View("ConfirmarRegistro", new RegistroConfirmarViewModel { Codigo = modelo.Codigo, Correo = modelo.Correo });
        }

        //paraRecuperar contraseña
        [HttpGet]
        public IActionResult Recuperar()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");
            return View(new RecuperarViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Recuperar(RecuperarViewModel modelo)
        {
            if (!ModelState.IsValid)
                return View(modelo);
            var correo = modelo.Correo.Trim();
            var (exito, mensaje) = await authApiCliente.SolicitarRecuperacionAsync(new RecuperarSolicitarDto { Correo = correo });
            if (!exito)
            {
                ModelState.AddModelError("", mensaje);
                return View(modelo);
            }
            ViewBag.Aviso = mensaje;
            return View("ConfirmarRecuperacion", new RecuperarConfirmarViewModel { Correo = correo });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarRecuperacion(RecuperarConfirmarViewModel modelo)
        {
            if (!ModelState.IsValid)
                return View(modelo);
            var dto = new RecuperarConfirmarDto
            {
                Correo = modelo.Correo,
                CodigoVerificacion = modelo.CodigoVerificacion.Trim(),
                ContrasenaNueva = modelo.ContrasenaNueva
            };
            var (exito, mensaje) = await authApiCliente.ConfirmarRecuperacionAsync(dto);
            if (!exito)
            {
                ModelState.AddModelError("", mensaje);
                return View(modelo);
            }
            TempData["Mensaje"] = mensaje;
            return RedirectToAction(nameof(Login));
        }
    }
}
