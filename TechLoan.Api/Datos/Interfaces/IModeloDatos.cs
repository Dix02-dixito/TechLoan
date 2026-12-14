using TechLoan.Api.Models;

namespace TechLoan.Api.Datos.Interfaces
{
    public interface IModeloDatos
    {
        Task<ModelosPaginadosDto> ListarModelosAsync(
            string? busqueda, int? idCategoria, bool soloActivos,
            int pagina, int registrosPorPagina);

        Task<ModeloEquipoDto?> ObtenerModeloAsync(int id);

        Task<int> RegistrarModeloAsync(ModeloEquipoDto modelo);

        Task ActualizarModeloAsync(int id, ModeloEquipoDto modelo);

        Task CambiarEstadoModeloAsync(int id, bool activo);
    }
}
