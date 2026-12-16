using TechLoan.Api.Models;

namespace TechLoan.Api.Datos.Interfaces;

public interface IIncidenciaDatos
{
    Task<List<IncidenciaListadoDto>> ListarIncidenciasAsync(
        int pagina,
        int registrosPorPagina
        );

    Task<IncidenciaDetalleDto?> ObtenerIncidenciaAsync(int idIncidencia);

    Task MarcarIncidenciaRevisadaAsync(
        int idIncidencia,
        int idAdministrador
        );
    Task<IncidenciasPaginadasDto> ListarIncidenciasPaginadasAsync(
    string? busqueda,
    byte? estado,
    int pagina,
    int registrosPorPagina
);
}
