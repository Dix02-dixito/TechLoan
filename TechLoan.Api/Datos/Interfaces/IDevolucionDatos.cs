using TechLoan.Api.Models;

namespace TechLoan.Api.Datos.Interfaces;


public interface IDevolucionDatos
{
    Task<List<DevolucionListadoDto>> ListarDevolucionesAsync(
        int pagina,
        int registrosPorPagina
        );

}
