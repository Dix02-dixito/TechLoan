using System.Data;
using Microsoft.Data.SqlClient;
using TechLoan.Api.Datos.Interfaces;
using TechLoan.Api.Models;

namespace TechLoan.Api.Datos.Implementaciones;


public class DevolucionDatos (IConfiguration configuration) : IDevolucionDatos
{
    private readonly string _cadenaConexion = configuration.GetConnectionString("TechLoan")!;

    public async Task<List<DevolucionListadoDto>> ListarDevolucionesAsync(int pagina , int registrosPorPagina)
    {
        var lista = new List<DevolucionListadoDto>();
        using var conexion = new SqlConnection(_cadenaConexion);

        using var comando = new SqlCommand("usp_ListarDevolucionesPendientes", conexion);
        comando.CommandType = CommandType.StoredProcedure;

        comando.Parameters.Add("@Busqueda", SqlDbType.NVarChar,100).Value = DBNull.Value;
        comando.Parameters.Add("@SoloVencidos", SqlDbType.Bit).Value = false;
        comando.Parameters.Add("@Pagina",SqlDbType.Int).Value = pagina;
        comando.Parameters.Add("@RegistrosPorPagina", SqlDbType.Int).Value = pagina;
        await conexion.OpenAsync();

        using var reader = await comando.ExecuteReaderAsync();

        while (await reader. ReadAsync())
        {
            int inventario =  reader.GetOrdinal("CodigoInventario");
            lista.Add(new DevolucionListadoDto
            {
                IdSolicitud = reader.GetInt32(reader.GetOrdinal("IdSolicitud")),
                CodigoSolicitud = reader.GetString(reader.GetOrdinal("CodigoSolicitud")),
                Solicitante = reader.GetString(reader.GetOrdinal("Solicitante")),
                Modelo = reader.GetString(reader.GetOrdinal("Modelo")),
                CodigoInventario = reader.IsDBNull(inventario) ? null : reader.GetString(inventario),
                DevolucionLimite = reader.GetDateTime(reader.GetOrdinal("DevolucionLimite")),
                EstaVencida = reader.GetBoolean(reader.GetOrdinal("EstaVencida")),
                MinutosAtraso = reader.GetInt32(reader.GetOrdinal("MinutosAtraso"))
            });


        }
        return lista;

    }

}
