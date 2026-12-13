using TechLoan.Api.Models;

namespace TechLoan.Api.Datos.Interfaces
{
    public interface ICategoriaDatos
    {
        Task<List<CategoriaDto>> ListarCategoriasAsync(bool soloActivas);
        Task<int> RegistrarCategoriaAsync(string nombre);
        Task ActualizarCategoriaAsync(int id, string nombre);
        Task CambiarEstadoCategoriaAsync(int id, bool activa);
    }
}