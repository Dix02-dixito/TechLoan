using TechLoan.Api.Models;

namespace TechLoan.Api.Datos.Interfaces
{
    public interface ICuentaDatos
    {
        Task<CuentaLoginDto?> ObtenerCuentaLoginAsync(string correo);

        Task<PersonaPadronDto> ValidarPadronRegistroAsync(string codigo, string correo);
        Task RegistrarCodigoVerificacionAsync(int idPersona, byte proposito, string codigoHash);
        Task<(bool Valido, int IntentosFallidos)> VerificarCodigoAsync(int idPersona, byte proposito, string codigoHash);
        Task<int> CrearCuentaAsync(int idPersona, string contrasenaHash);

        Task CambiarContrasenaAsync(int idCuenta, string nuevaContrasenaHash);

        Task<CuentaLoginDto?> ObtenerCuentaPorIdAsync(int idCuenta);
    }
}
