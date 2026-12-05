using Microsoft.Data.SqlClient;
using System.Data;
using TechLoan.Api.Datos.Interfaces;
using TechLoan.Api.Models;

namespace TechLoan.Api.Datos.Implementaciones
{
    public class UsuarioDatos(IConfiguration configuration) : IUsuarioDatos
    {
        private readonly string _cadenaConexion = configuration.GetConnectionString("TechLoan")!;

        public async Task<UsuariosPaginadosDto> ListarUsuariosAsync(string? busqueda, int? tipoPersona, bool? activo,
                                                                    int pagina, int registrosPorPagina)
        {
            var lista = new List<UsuarioListadoDto>();
            int totalRegistros = 0;
            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand("usp_ListarUsuarios", conexion);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add("@Busqueda", SqlDbType.NVarChar, 100).Value = (object?)busqueda ?? DBNull.Value;
            comando.Parameters.Add("@TipoPersona", SqlDbType.TinyInt).Value = (object?)tipoPersona ?? DBNull.Value;
            comando.Parameters.Add("@Activo", SqlDbType.Bit).Value = (object?)activo ?? DBNull.Value;
            comando.Parameters.Add("@Pagina", SqlDbType.Int).Value = pagina;
            comando.Parameters.Add("@RegistrosPorPagina", SqlDbType.Int).Value = registrosPorPagina;
            await conexion.OpenAsync();
            using var reader = await comando.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                totalRegistros = reader.GetInt32(reader.GetOrdinal("TotalRegistros"));
                lista.Add(new UsuarioListadoDto
                {
                    IdPersona = reader.GetInt32(reader.GetOrdinal("IdPersona")),
                    Dni = reader.GetString(reader.GetOrdinal("Dni")),
                    Nombres = reader.GetString(reader.GetOrdinal("Nombres")),
                    Apellidos = reader.GetString(reader.GetOrdinal("Apellidos")),
                    CorreoInstitucional = reader.GetString(reader.GetOrdinal("CorreoInstitucional")),
                    TipoPersona = reader.GetByte(reader.GetOrdinal("TipoPersona")),
                    Activo = reader.GetBoolean(reader.GetOrdinal("Activo")),
                    Codigo = reader.IsDBNull(reader.GetOrdinal("Codigo")) ? null : reader.GetString(reader.GetOrdinal("Codigo")),
                    TieneCuenta = reader.GetBoolean(reader.GetOrdinal("TieneCuenta"))
                });
            }
            return new UsuariosPaginadosDto
            {
                Pagina = pagina,
                RegistrosPorPagina = registrosPorPagina,
                TotalRegistros = totalRegistros,
                TotalPaginas = (int)Math.Ceiling((double)totalRegistros / registrosPorPagina),
                Datos = lista
            };
        }
    }
}
