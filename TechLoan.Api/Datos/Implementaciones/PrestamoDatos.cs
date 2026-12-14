using Microsoft.Data.SqlClient;
using System.Data;
using TechLoan.Api.Datos.Interfaces;
using TechLoan.Api.Models;

namespace TechLoan.Api.Datos.Implementaciones
{
    public class PrestamoDatos(IConfiguration configuration) : IPrestamoDatos
    {
        private readonly string _cadenaConexion =
            configuration.GetConnectionString("TechLoan")!;

        public async Task<List<PrestamoListadoDto>> ListarMisPrestamosAsync(
            int idPersona)
        {
            var lista = new List<PrestamoListadoDto>();

            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand("usp_ListarMisPrestamos", conexion);

            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.Add("@IdPersona", SqlDbType.Int).Value = idPersona;

            await conexion.OpenAsync();

            using var reader = await comando.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                lista.Add(new PrestamoListadoDto
                {
                    IdPrestamo = reader.GetInt32(reader.GetOrdinal("IdPrestamo")),
                    IdSolicitud = reader.GetInt32(reader.GetOrdinal("IdSolicitud")),
                    CodigoSolicitud = reader.GetString(reader.GetOrdinal("CodigoSolicitud")),

                    Modelo = reader.GetString(reader.GetOrdinal("Modelo")),
                    Marca = reader.GetString(reader.GetOrdinal("Marca")),

                    CodigoInventario = reader.IsDBNull(reader.GetOrdinal("CodigoInventario"))
                        ? null
                        : reader.GetString(reader.GetOrdinal("CodigoInventario")),

                    FechaEntregaReal = reader.GetDateTime(reader.GetOrdinal("FechaEntregaReal")),
                    DevolucionLimite = reader.GetDateTime(reader.GetOrdinal("DevolucionLimite")),

                    FechaDevolucionReal = reader.IsDBNull(reader.GetOrdinal("FechaDevolucionReal"))
                        ? null
                        : reader.GetDateTime(reader.GetOrdinal("FechaDevolucionReal")),

                    CondicionEntrega = reader.GetString(reader.GetOrdinal("CondicionEntrega")),

                    CondicionDevolucion = reader.IsDBNull(reader.GetOrdinal("CondicionDevolucion"))
                        ? null
                        : reader.GetString(reader.GetOrdinal("CondicionDevolucion")),

                    EstadoPrestamo = reader.GetString(reader.GetOrdinal("EstadoPrestamo")),
                    EstaVencido = reader.GetBoolean(reader.GetOrdinal("EstaVencido"))
                });
            }

            return lista;
        }
    }
}
