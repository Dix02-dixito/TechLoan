using TechLoan.Api.Models;

namespace TechLoan.Api.Datos.Interfaces
{
    public interface IUsuarioDatos
    {
        Task<UsuariosPaginadosDto> ListarUsuariosAsync(string? busqueda, int? tipoPersona, bool? activo,
                                                    int pagina, int registrosPorPagina);

        Task<int> RegistrarPersonaPadronAsync(UsuarioRegistroDto modelo);
        Task<(int IdPersona, int IdCuenta)> CrearEncargadoAsync(EncargadoRegistroDto modelo, string contrasenaHash);

        Task<UsuarioDetalleDto?> ObtenerUsuarioAsync(int id);
        Task ActualizarUsuarioAsync(int id, UsuarioActualizacionDto modelo);
        Task CambiarEstadoUsuarioAsync(int id, bool activo);
    }
}
