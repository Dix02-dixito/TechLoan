using Microsoft.AspNetCore.Mvc;
using TechLoan.Api.Datos.Interfaces;
using TechLoan.Api.Models;
using TechLoan.Api.Servicios;

namespace TechLoan.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController(ICuentaDatos cuentaDatos, ITokenService tokenService,
                            ICodigoServicio codigoServicio, ICorreoServicio correoServicio) : ControllerBase
{
    private const byte PropositoRegistro = 1;
    private const int MaxIntentosCodigo = 3;
    private const byte PropositoRecuperacion = 2;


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

    //crearcuenta
    [HttpPost("registro/validar")]
    public async Task<IActionResult> ValidarRegistro([FromBody] RegistroValidarDto modelo)
    {
        var persona = await cuentaDatos.ValidarPadronRegistroAsync(modelo.Codigo.Trim(), modelo.Correo.Trim());
        var codigo = codigoServicio.GenerarCodigo();
        await cuentaDatos.RegistrarCodigoVerificacionAsync(persona.IdPersona, PropositoRegistro,
                                                           codigoServicio.CalcularHash(persona.IdPersona, codigo));
        await correoServicio.EnviarCodigoAsync(persona.CorreoInstitucional, codigo);
        return Ok(new { mensaje = "Te enviamos un código de verificación. Vence en 60 segundos." });
    }

    [HttpPost("registro/confirmar")]
    public async Task<IActionResult> ConfirmarRegistro([FromBody] RegistroConfirmarDto modelo)
    {
        // Se vuelve a validar el padrón: no se confía en datos que mande el cliente
        var persona = await cuentaDatos.ValidarPadronRegistroAsync(modelo.Codigo.Trim(), modelo.Correo.Trim());
        var hash = codigoServicio.CalcularHash(persona.IdPersona, modelo.CodigoVerificacion.Trim());
        var (valido, intentos) = await cuentaDatos.VerificarCodigoAsync(persona.IdPersona, PropositoRegistro, hash);
        if (!valido)
        {
            int restantes = Math.Max(0, MaxIntentosCodigo - intentos);
            return BadRequest(new { mensaje = $"El código es incorrecto. Intentos restantes: {restantes}." });
        }
        var contrasenaHash = BCrypt.Net.BCrypt.HashPassword(modelo.Contrasena);
        var idCuenta = await cuentaDatos.CrearCuentaAsync(persona.IdPersona, contrasenaHash);
        return StatusCode(StatusCodes.Status201Created,
            new { idCuenta, mensaje = "Tu cuenta se creó correctamente. Ya puedes iniciar sesión." });
    }

    //contraseñasss
    [HttpPost("recuperar/solicitar")]
    public async Task<IActionResult> SolicitarRecuperacion([FromBody] RecuperarSolicitarDto modelo)
    {
        var correo = modelo.Correo.Trim();
        var cuenta = await cuentaDatos.ObtenerCuentaLoginAsync(correo);
        if (cuenta != null)
        {
            var codigo = codigoServicio.GenerarCodigo();
            await cuentaDatos.RegistrarCodigoVerificacionAsync(cuenta.IdPersona, PropositoRecuperacion,
                                                               codigoServicio.CalcularHash(cuenta.IdPersona, codigo));
            await correoServicio.EnviarCodigoAsync(correo, codigo);
        }
        // Misma respuesta exista o no la cuenta, para no revelar quién tiene cuenta
        return Ok(new { mensaje = "Si el correo está registrado, te enviamos un código de verificación. Vence en 60 segundos." });
    }

    [HttpPost("recuperar/confirmar")]
    public async Task<IActionResult> ConfirmarRecuperacion([FromBody] RecuperarConfirmarDto modelo)
    {
        var cuenta = await cuentaDatos.ObtenerCuentaLoginAsync(modelo.Correo.Trim());
        if (cuenta == null)
            return BadRequest(new { mensaje = "El código no existe o ya venció. Solicita uno nuevo." });

        var hash = codigoServicio.CalcularHash(cuenta.IdPersona, modelo.CodigoVerificacion.Trim());
        var (valido, intentos) = await cuentaDatos.VerificarCodigoAsync(cuenta.IdPersona, PropositoRecuperacion, hash);
        if (!valido)
        {
            int restantes = Math.Max(0, MaxIntentosCodigo - intentos);
            return BadRequest(new { mensaje = $"El código es incorrecto. Intentos restantes: {restantes}." });
        }
        await cuentaDatos.CambiarContrasenaAsync(cuenta.IdCuenta, BCrypt.Net.BCrypt.HashPassword(modelo.ContrasenaNueva));
        return Ok(new { mensaje = "Tu contraseña se actualizó. Ya puedes iniciar sesión." });
    }
}