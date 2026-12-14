using Microsoft.Data.SqlClient;
using System.Data;
using TechLoan.Api.Datos.Interfaces;
using TechLoan.Api.Models;

namespace TechLoan.Api.Datos.Implementaciones
{
    public class CatalogoDatos(IConfiguration configuration) : ICatalogoDatos
    {
        private readonly string _cadenaConexion =
            configuration.GetConnectionString("TechLoan")!;

        public async Task<CatalogoPaginadoDto> ListarCatalogoAsync(
            string? busqueda,
            int? idCategoria,
            DateTime? recojo,
            DateTime? limite,
            int pagina,
            int registrosPorPagina)
        {
            var lista = new List<CatalogoEquipoDto>();
            int totalRegistros = 0;

            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand("usp_ListarCatalogo", conexion);

            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add("@Busqueda", SqlDbType.NVarChar, 100).Value =
                (object?)busqueda ?? DBNull.Value;
            comando.Parameters.Add("@IdCategoria", SqlDbType.Int).Value =
                (object?)idCategoria ?? DBNull.Value;
            comando.Parameters.Add("@Recojo", SqlDbType.DateTime2).Value =
                (object?)recojo ?? DBNull.Value;
            comando.Parameters.Add("@Limite", SqlDbType.DateTime2).Value =
                (object?)limite ?? DBNull.Value;
            comando.Parameters.Add("@Pagina", SqlDbType.Int).Value = pagina;
            comando.Parameters.Add("@RegistrosPorPagina", SqlDbType.Int).Value =
                registrosPorPagina;

            await conexion.OpenAsync();

            using var reader = await comando.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                totalRegistros = reader.GetInt32(reader.GetOrdinal("TotalRegistros"));

                lista.Add(new CatalogoEquipoDto
                {
                    IdModelo = reader.GetInt32(reader.GetOrdinal("IdModelo")),
                    Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
                    Marca = reader.GetString(reader.GetOrdinal("Marca")),
                    FotoUrl = reader.IsDBNull(reader.GetOrdinal("FotoUrl"))
                        ? null : reader.GetString(reader.GetOrdinal("FotoUrl")),
                    Accesorios = reader.IsDBNull(reader.GetOrdinal("Accesorios"))
                        ? null : reader.GetString(reader.GetOrdinal("Accesorios")),
                    Categoria = reader.GetString(reader.GetOrdinal("Categoria")),
                    UnidadesDisponibles = reader.GetInt32(
                        reader.GetOrdinal("UnidadesDisponibles"))
                });
            }

            return new CatalogoPaginadoDto
            {
                Pagina = pagina,
                RegistrosPorPagina = registrosPorPagina,
                TotalRegistros = totalRegistros,
                TotalPaginas = (int)Math.Ceiling(
                    (double)totalRegistros / registrosPorPagina),
                Datos = lista
            };
        }

        public async Task<int> ConsultarDisponibilidadAsync(
            int idModelo,
            DateTime recojo,
            DateTime limite)
        {
            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand("usp_ConsultarDisponibilidad", conexion);

            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add("@IdModelo", SqlDbType.Int).Value = idModelo;
            comando.Parameters.Add("@Recojo", SqlDbType.DateTime2).Value = recojo;
            comando.Parameters.Add("@Limite", SqlDbType.DateTime2).Value = limite;

            await conexion.OpenAsync();

            var resultado = await comando.ExecuteScalarAsync();

            return Convert.ToInt32(resultado);
        }


        public async Task<ModeloEquipoDto?> ObtenerModeloAsync(int idModelo)
        {
            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand("usp_ObtenerModelo", conexion);

            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add("@IdModelo", SqlDbType.Int).Value = idModelo;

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
                        ? null
                        : reader.GetString(reader.GetOrdinal("FotoUrl")),

                    Accesorios = reader.IsDBNull(reader.GetOrdinal("Accesorios"))
                        ? null
                        : reader.GetString(reader.GetOrdinal("Accesorios")),

                    Categoria = reader.GetString(reader.GetOrdinal("Categoria")),
                    Activo = reader.GetBoolean(reader.GetOrdinal("Activo"))
                };
            }

            return null;
        }

    }
}
