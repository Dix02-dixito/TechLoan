using TechLoan.Api.Models;

namespace TechLoan.Api.Datos.Interfaces;

public interface IEntregaDatos
{
    Task<EntregasPaginadasDto> ListarPendientesAsync(string? busqueda, int pagina, int registrosPorPagina);
    Task<int> ConfirmarEntregaAsync(int idSolicitud, ConfirmarEntregaDto modelo, int idEncargado);
    Task AnularReservaAsync(int idSolicitud, string motivo, int idEncargado);
}
