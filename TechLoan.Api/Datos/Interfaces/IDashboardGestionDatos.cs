using TechLoan.Api.Models;

namespace TechLoan.Api.Datos.Interfaces;

public interface IDashboardGestionDatos
{
    Task<DashboardEncargadoDto> ObtenerDashboardEncargadoAsync();
    Task<DashboardAdministradorDto> ObtenerDashboardAdministradorAsync();
}