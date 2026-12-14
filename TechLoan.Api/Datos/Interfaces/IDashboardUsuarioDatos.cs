using TechLoan.Api.Models;

namespace TechLoan.Api.Datos.Interfaces
{
    public interface IDashboardUsuarioDatos
    {
        Task<DashboardUsuarioDto> ObtenerDashboardAsync(int idPersona);
    }
}
