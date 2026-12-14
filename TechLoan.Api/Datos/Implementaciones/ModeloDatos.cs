using Microsoft.Data.SqlClient;
using System.Data;
using TechLoan.Api.Datos.Interfaces;
using TechLoan.Api.Models;

namespace TechLoan.Api.Datos.Implementaciones
{
    public class ModeloDatos(IConfiguration configuration) : IModeloDatos
    {
        private readonly string _cadenaConexion =
            configuration.GetConnectionString("TechLoan")!;

        public async Task<ModelosPaginadosDto> ListarModelosAsync(
            string? busqueda, int? idCategoria, bool soloActivos,
            int pagina, int registrosPorPagina)
        {
            var lista = new List<ModeloEquipoDto>();
            int totalRegistros = 0;

            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand("usp_ListarModelos", conexion);

            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add("@Busqueda", SqlDbType.NVarChar, 100).Value =
                (object?)busqueda ?? DBNull.Value;
            comando.Parameters.Add("@IdCategoria", SqlDbType.Int).Value =
                (object?)idCategoria ?? DBNull.Value;
            comando.Parameters.Add("@SoloActivos", SqlDbType.Bit).Value = soloActivos;
            comando.Parameters.Add("@Pagina", SqlDbType.Int).Value = pagina;
            comando.Parameters.Add("@RegistrosPorPagina", SqlDbType.Int).Value = registrosPorPagina;

            await conexion.OpenAsync();

            using var reader = await comando.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                totalRegistros = reader.GetInt32(reader.GetOrdinal("TotalRegistros"));

                lista.Add(new ModeloEquipoDto
                {
                    IdModelo = reader.GetInt32(reader.GetOrdinal("IdModelo")),
                    IdCategoria = reader.GetInt32(reader.GetOrdinal("IdCategoria")),
                    Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
                    Marca = reader.GetString(reader.GetOrdinal("Marca")),
                    FotoUrl = reader.IsDBNull(reader.GetOrdinal("FotoUrl"))
                        ? null : reader.GetString(reader.GetOrdinal("FotoUrl")),
                    Accesorios = reader.IsDBNull(reader.GetOrdinal("Accesorios"))
                        ? null : reader.GetString(reader.GetOrdinal("Accesorios")),
                    Categoria = reader.GetString(reader.GetOrdinal("Categoria")),
                    Activo = reader.GetBoolean(reader.GetOrdinal("Activo")),
                    Unidades = reader.GetInt32(reader.GetOrdinal("Unidades"))
                });
            }

            return new ModelosPaginadosDto
            {
                Pagina = pagina,
                RegistrosPorPagina = registrosPorPagina,
                TotalRegistros = totalRegistros,
                TotalPaginas = (int)Math.Ceiling((double)totalRegistros / registrosPorPagina),
                Datos = lista
            };
        }

        public async Task<ModeloEquipoDto?> ObtenerModeloAsync(int id)
        {
            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand("usp_ObtenerModelo", conexion);

            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add("@IdModelo", SqlDbType.Int).Value = id;

            await conexion.OpenAsync();

            using var reader = await comando.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new ModeloEquipoDto
                {
                    IdModelo = reader.GetInt32(reader.GetOrdinal("IdModelo")),
                    IdCategoria = reader.GetInt32(reader.GetOrdinal("IdCategoria")),
                    Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
                    Marca = reader.GetString(reader.GetOrdinal("Marca")),
                    FotoUrl = reader.IsDBNull(reader.GetOrdinal("FotoUrl"))
                        ? null : reader.GetString(reader.GetOrdinal("FotoUrl")),
                    Accesorios = reader.IsDBNull(reader.GetOrdinal("Accesorios"))
                        ? null : reader.GetString(reader.GetOrdinal("Accesorios")),
                    Categoria = reader.GetString(reader.GetOrdinal("Categoria")),
                    Activo = reader.GetBoolean(reader.GetOrdinal("Activo"))
                };
            }

            return null;
        }

        public async Task<int> RegistrarModeloAsync(ModeloEquipoDto modelo)
        {
            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand("usp_RegistrarModelo", conexion);

            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add("@IdCategoria", SqlDbType.Int).Value = modelo.IdCategoria;
            comando.Parameters.Add("@Nombre", SqlDbType.NVarChar, 100).Value = modelo.Nombre;
            comando.Parameters.Add("@Marca", SqlDbType.NVarChar, 50).Value = modelo.Marca;
            comando.Parameters.Add("@FotoUrl", SqlDbType.NVarChar, 300).Value =
                (object?)modelo.FotoUrl ?? DBNull.Value;
            comando.Parameters.Add("@Accesorios", SqlDbType.NVarChar, 300).Value =
                (object?)modelo.Accesorios ?? DBNull.Value;

            await conexion.OpenAsync();

            return Convert.ToInt32(await comando.ExecuteScalarAsync());
        }

        public async Task ActualizarModeloAsync(int id, ModeloEquipoDto modelo)
        {
            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand("usp_ActualizarModelo", conexion);

            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add("@IdModelo", SqlDbType.Int).Value = id;
            comando.Parameters.Add("@IdCategoria", SqlDbType.Int).Value = modelo.IdCategoria;
            comando.Parameters.Add("@Nombre", SqlDbType.NVarChar, 100).Value = modelo.Nombre;
            comando.Parameters.Add("@Marca", SqlDbType.NVarChar, 50).Value = modelo.Marca;
            comando.Parameters.Add("@FotoUrl", SqlDbType.NVarChar, 300).Value =
                (object?)modelo.FotoUrl ?? DBNull.Value;
            comando.Parameters.Add("@Accesorios", SqlDbType.NVarChar, 300).Value =
                (object?)modelo.Accesorios ?? DBNull.Value;

            await conexion.OpenAsync();
            await comando.ExecuteNonQueryAsync();
        }

        public async Task CambiarEstadoModeloAsync(int id, bool activo)
        {
            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand("usp_CambiarEstadoModelo", conexion);

            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add("@IdModelo", SqlDbType.Int).Value = id;
            comando.Parameters.Add("@Activo", SqlDbType.Bit).Value = activo;

            await conexion.OpenAsync();
            await comando.ExecuteNonQueryAsync();
        }
    }
}
