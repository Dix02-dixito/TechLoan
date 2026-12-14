using TechLoan.Api.Models;

namespace TechLoan.Api.Datos.Interfaces
{
    public interface ICatalogoDatos
    {
        Task<CatalogoPaginadoDto> ListarCatalogoAsync(
            string? busqueda,
            int? idCategoria,
            DateTime? recojo,
            DateTime? limite,
            int pagina,
            int registrosPorPagina
         );

        Task<int> ConsultarDisponibilidadAsync(
            int idModelo,
            DateTime recojo,
            DateTime limite
         );

        Task<ModeloEquipoDto?> ObtenerModeloAsync(int idModelo);
    }
}