using TechLoan.Api.Models;

namespace TechLoan.Api.Datos.Interfaces;


public interface IDevolucionDatos
{
    Task<List<DevolucionListadoDto>> ListarDevolucionesAsync(
       string? busqueda,
       bool soloVencidos,
       int pagina,
       int registrosPorPagina
   );

    Task<DevolucionesPaginadasDto>
        ListarDevolucionesPaginadasAsync(
            string? busqueda,
            bool soloVencidos,
            int pagina,
            int registrosPorPagina
        );

    Task<EntregaDetalleDto?> ObtenerEntregaAsync(
        int idSolicitud
    );

    Task<DevolucionRegistroRespuestaDto>
        ConfirmarDevolucionAsync(
            int idSolicitud,
            int idEncargado,
            DevolucionRegistroDto modelo
        );

}
