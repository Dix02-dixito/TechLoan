using Microsoft.AspNetCore.Mvc;
using TechLoan.Api.Models;
using TechLoan.Api.Repositorio;
using TechLoan.Api.Servicios;

namespace TechLoan.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly ICuentaRepository _cuentas;
    private readonly ITokenService _tokens;

    public AuthController(ICuentaRepository cuentas, ITokenService tokens)
    {
        _cuentas = cuentas;
        _tokens = tokens;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Correo) || string.IsNullOrWhiteSpace(request.Contrasena))
            return BadRequest(new { mensaje = "Ingresa tu correo y tu contraseña." });

        var cuenta = await _cuentas.ObtenerCuentaLoginAsync(request.Correo.Trim());
        if (cuenta is null || !ContrasenaValida(request.Contrasena, cuenta.ContrasenaHash))
            return Unauthorized(new { mensaje = "Correo o contraseña incorrectos." });

        var (token, expira) = _tokens.GenerarToken(cuenta);
        return Ok(new LoginResponse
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

    // Si el hash guardado no es un BCrypt válido (por ejemplo REEMPLAZAR_HASH), se trata como contraseña incorrecta
    private static bool ContrasenaValida(string contrasena, string hash)
    {
        try { return BCrypt.Net.BCrypt.Verify(contrasena, hash); }
        catch { return false; }
    }
}