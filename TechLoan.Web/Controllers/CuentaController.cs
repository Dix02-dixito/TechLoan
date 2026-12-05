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
    }
}
