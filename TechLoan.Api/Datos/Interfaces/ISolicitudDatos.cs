using TechLoan.Api.Models;

namespace TechLoan.Api.Datos.Interfaces
{
    public interface ISolicitudDatos
    {
        Task<(int IdSolicitud, string CodigoSolicitud)> RegistrarSolicitudAsync(
            int idPersona, RegistrarSolicitudDto modelo);

        Task<SolicitudesPaginadasDto> ListarMisSolicitudesAsync(
            int idPersona, string? busqueda, byte? estado,
            DateTime? desde, DateTime? hasta,
            int pagina, int registrosPorPagina);

        Task CancelarSolicitudAsync(int idSolicitud, int idPersona);

        Task<DetalleSolicitudDto?> ObtenerDetalleSolicitudAsync(
            int idSolicitud, int? idPersona);
    }
}