using TechLoan.Api.Models;

namespace TechLoan.Api.Datos.Interfaces
{
    public interface IPrestamoDatos
    {
        Task<List<PrestamoListadoDto>> ListarMisPrestamosAsync(int idPersona);
    }
}
