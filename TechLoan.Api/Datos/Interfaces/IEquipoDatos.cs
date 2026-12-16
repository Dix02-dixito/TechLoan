using TechLoan.Api.Models;

namespace TechLoan.Api.Datos.Interfaces;

public interface IEquipoDatos
{
    Task<EquiposPaginadosDto> ListarEquiposAsync(string? busqueda, int? idCategoria, string? estadoActual,
                                                    int pagina, int registrosPorPagina);
    Task<EquipoDetalleDto?> ObtenerEquipoAsync(int id);
    Task<int> RegistrarEquipoAsync(EquipoRegistroDto modelo);
    Task ActualizarEquipoAsync(int id, EquipoActualizacionDto modelo);
    Task CambiarEstadoTecnicoAsync(int id, byte estadoTecnico);
}