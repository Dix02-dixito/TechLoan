using Microsoft.Data.SqlClient;
using System.Data;
using TechLoan.Api.Datos.Interfaces;
using TechLoan.Api.Models;

namespace TechLoan.Api.Datos.Implementaciones
{
    public class CategoriaDatos(IConfiguration configuration) : ICategoriaDatos
    {
        private readonly string _cadenaConexion =
            configuration.GetConnectionString("TechLoan")!;

        public async Task<List<CategoriaDto>> ListarCategoriasAsync(bool soloActivas)
        {
            var lista = new List<CategoriaDto>();

            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand("usp_ListarCategorias", conexion);

            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add("@SoloActivas", SqlDbType.Bit).Value = soloActivas;

            await conexion.OpenAsync();

            using var reader = await comando.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                lista.Add(new CategoriaDto
                {
                    IdCategoria = reader.GetInt32(reader.GetOrdinal("IdCategoria")),
                    Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
                    Activa = reader.GetBoolean(reader.GetOrdinal("Activa"))
                });
            }

            return lista;
        }

        public async Task<int> RegistrarCategoriaAsync(string nombre)
        {
            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand("usp_RegistrarCategoria", conexion);

            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add("@Nombre", SqlDbType.NVarChar, 50).Value = nombre;

            await conexion.OpenAsync();

            return Convert.ToInt32(await comando.ExecuteScalarAsync());
        }

        public async Task ActualizarCategoriaAsync(int id, string nombre)
        {
            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand("usp_ActualizarCategoria", conexion);

            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add("@IdCategoria", SqlDbType.Int).Value = id;
            comando.Parameters.Add("@Nombre", SqlDbType.NVarChar, 50).Value = nombre;

            await conexion.OpenAsync();
            await comando.ExecuteNonQueryAsync();
        }

        public async Task CambiarEstadoCategoriaAsync(int id, bool activa)
        {
            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand("usp_CambiarEstadoCategoria", conexion);

            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add("@IdCategoria", SqlDbType.Int).Value = id;
            comando.Parameters.Add("@Activa", SqlDbType.Bit).Value = activa;

            await conexion.OpenAsync();
            await comando.ExecuteNonQueryAsync();
        }
    }
}
