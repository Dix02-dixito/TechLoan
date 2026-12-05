using TechLoan.Api.Models;

namespace TechLoan.Api.Datos.Interfaces
{
    public interface IUsuarioDatos
    {
        Task<UsuariosPaginadosDto> ListarUsuariosAsync(string? busqueda, int? tipoPersona, bool? activo,
                                                    int pagina, int registrosPorPagina);
    }
}
