using TechLoan.Api.Models;

namespace TechLoan.Api.Datos.Interfaces
{
    public interface ICuentaDatos
    {
        Task<CuentaLoginDto?> ObtenerCuentaLoginAsync(string correo);
    }
}
