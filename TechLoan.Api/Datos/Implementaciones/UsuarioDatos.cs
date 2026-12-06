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

        public async Task<int> RegistrarPersonaPadronAsync(UsuarioRegistroDto modelo)
        {
            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand("usp_RegistrarPersonaPadron", conexion);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add("@Dni", SqlDbType.Char, 8).Value = modelo.Dni;
            comando.Parameters.Add("@Nombres", SqlDbType.NVarChar, 80).Value = modelo.Nombres;
            comando.Parameters.Add("@Apellidos", SqlDbType.NVarChar, 80).Value = modelo.Apellidos;
            comando.Parameters.Add("@Correo", SqlDbType.NVarChar, 120).Value = modelo.Correo;
            comando.Parameters.Add("@TipoPersona", SqlDbType.TinyInt).Value = modelo.TipoPersona;
            comando.Parameters.Add("@Codigo", SqlDbType.NVarChar, 20).Value = modelo.Codigo;
            await conexion.OpenAsync();
            var resultado = await comando.ExecuteScalarAsync();
            return Convert.ToInt32(resultado);
        }

        public async Task<(int IdPersona, int IdCuenta)> CrearEncargadoAsync(EncargadoRegistroDto modelo, string contrasenaHash)
        {
            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand("usp_CrearEncargado", conexion);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add("@Dni", SqlDbType.Char, 8).Value = modelo.Dni;
            comando.Parameters.Add("@Nombres", SqlDbType.NVarChar, 80).Value = modelo.Nombres;
            comando.Parameters.Add("@Apellidos", SqlDbType.NVarChar, 80).Value = modelo.Apellidos;
            comando.Parameters.Add("@Correo", SqlDbType.NVarChar, 120).Value = modelo.Correo;
            comando.Parameters.Add("@ContrasenaTemporalHash", SqlDbType.NVarChar, 200).Value = contrasenaHash;
            await conexion.OpenAsync();
            using var reader = await comando.ExecuteReaderAsync();
            await reader.ReadAsync();
            return (reader.GetInt32(reader.GetOrdinal("IdPersona")), reader.GetInt32(reader.GetOrdinal("IdCuenta")));
        }

        public async Task<UsuarioDetalleDto?> ObtenerUsuarioAsync(int id)
        {
            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand("usp_ObtenerUsuario", conexion);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add("@IdPersona", SqlDbType.Int).Value = id;
            await conexion.OpenAsync();
            using var reader = await comando.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new UsuarioDetalleDto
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
                };
            }
            return null;
        }

        public async Task ActualizarUsuarioAsync(int id, UsuarioActualizacionDto modelo)
        {
            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand("usp_ActualizarUsuario", conexion);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add("@IdPersona", SqlDbType.Int).Value = id;
            comando.Parameters.Add("@Nombres", SqlDbType.NVarChar, 80).Value = modelo.Nombres;
            comando.Parameters.Add("@Apellidos", SqlDbType.NVarChar, 80).Value = modelo.Apellidos;
            comando.Parameters.Add("@Correo", SqlDbType.NVarChar, 120).Value = modelo.Correo;
            await conexion.OpenAsync();
            await comando.ExecuteNonQueryAsync();
        }

        public async Task CambiarEstadoUsuarioAsync(int id, bool activo)
        {
            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand("usp_CambiarEstadoUsuario", conexion);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add("@IdPersona", SqlDbType.Int).Value = id;
            comando.Parameters.Add("@Activo", SqlDbType.Bit).Value = activo;
            await conexion.OpenAsync();
            await comando.ExecuteNonQueryAsync();
        }
    }
}
