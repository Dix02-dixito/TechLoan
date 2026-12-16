using TechLoan.Api.Models;

namespace TechLoan.Api.Datos.Interfaces;

public interface IRevisionSolicitudDatos
{
    Task<RevisionPaginadaDto> ListarSolicitudesAsync(string? busqueda, byte? estado, int pagina, int registrosPorPagina);
    Task<List<UnidadDisponibleDto>> ListarUnidadesDisponiblesAsync(int idSolicitud);
    Task AprobarSolicitudAsync(int idSolicitud, AprobarSolicitudDto modelo, int idEncargado);
    Task RechazarSolicitudAsync(int idSolicitud, string motivo, int idEncargado);
    Task<DetalleSolicitudDto?> ObtenerDetalleAsync(int idSolicitud);
}