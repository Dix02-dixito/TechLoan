using TechLoan.Api.Models;

namespace TechLoan.Api.Datos.Interfaces;

public interface ISancionDatos
{
    Task<int> RegistrarSancionAsync(SancionRegistroDto modelo, int idAdministrador);
    Task<SancionesPaginadasDto> ListarSancionesAsync(string? busqueda, byte? estado, int pagina, int registrosPorPagina);

    Task<SancionDetalleDto?> ObtenerSancionAsync(int idSancion);

    Task AnularSancionAsync(int idSancion, SancionAnulacionDto modelo, int idAdministrador);
}
