using Microsoft.AspNetCore.Mvc;
using TechLoan.Api.Datos.Interfaces;
using TechLoan.Api.Models;
using TechLoan.Api.Servicios;

namespace TechLoan.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController(ICuentaDatos cuentaDatos, ITokenService tokenService) : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto modelo)
    {
        if (string.IsNullOrWhiteSpace(modelo.Correo) || string.IsNullOrWhiteSpace(modelo.Contrasena))
            return BadRequest(new { mensaje = "Ingresa tu correo y tu contraseña." });

        var cuenta = await cuentaDatos.ObtenerCuentaLoginAsync(modelo.Correo.Trim());
        if (cuenta is null || !ContrasenaValida(modelo.Contrasena, cuenta.ContrasenaHash))
            return Unauthorized(new { mensaje = "Correo o contraseña incorrectos." });

        var (token, expira) = tokenService.GenerarToken(cuenta);
        return Ok(new LoginRespuestaDto
        {
            Token = token,
            ExpiraEn = expira,
            IdCuenta = cuenta.IdCuenta,
            IdPersona = cuenta.IdPersona,
            Rol = cuenta.Rol.ToString(),
            NombreCompleto = $"{cuenta.Nombres} {cuenta.Apellidos}",
            DebeCambiarContrasena = cuenta.DebeCambiarContrasena
        });
    }

    // Si el hash no es un BCrypt válido, se trata como contraseña incorrecta
    private static bool ContrasenaValida(string contrasena, string hash)
    {
        try { return BCrypt.Net.BCrypt.Verify(contrasena, hash); }
        catch { return false; }
    }
}