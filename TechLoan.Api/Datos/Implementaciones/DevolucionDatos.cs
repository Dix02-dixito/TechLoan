using System.Data;
using Microsoft.Data.SqlClient;
using TechLoan.Api.Datos.Interfaces;
using TechLoan.Api.Models;

namespace TechLoan.Api.Datos.Implementaciones;


public class DevolucionDatos (IConfiguration configuration) : IDevolucionDatos
{
    private readonly string _cadenaConexion = configuration.GetConnectionString("TechLoan")!;

    public async Task<List<DevolucionListadoDto>>
    ListarDevolucionesAsync(string? busqueda,bool soloVencidos,int pagina,int registrosPorPagina)
    {
        var resultado =await ListarDevolucionesPaginadasAsync( busqueda, soloVencidos, pagina, registrosPorPagina );

        
        return resultado.Datos;
    }

    public async Task<EntregaDetalleDto?> ObtenerEntregaAsync(int idSolicitud)
    {

        using var conexion = new SqlConnection(_cadenaConexion);

        using var comando = new SqlCommand("usp_ObtenerEntrega", conexion);

        comando.CommandType = CommandType.StoredProcedure;

        comando.Parameters.Add("@IdSolicitud", SqlDbType.Int).Value = idSolicitud;

        await conexion.OpenAsync();

        using var reader = await comando.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return new EntregaDetalleDto
            { 
             IdPrestamo = reader.GetInt32(reader.GetOrdinal("IdPrestamo")),
             CodigoInventario = reader.GetString(reader.GetOrdinal("CodigoInventario")),
             FechaEntregaReal = reader.GetDateTime(reader.GetOrdinal("FechaEntregaReal")),
             CondicionEntrega = reader.GetString(reader.GetOrdinal("CondicionEntrega")),
             AccesoriosEntrega = reader.IsDBNull(reader.GetOrdinal("AccesoriosEntrega")) ? null : reader.GetString(reader.GetOrdinal("AccesoriosEntrega")),
             FotoEntregaUrl = reader.IsDBNull(reader.GetOrdinal("FotoEntregaUrl")) ? null : reader.GetString(reader.GetOrdinal("FotoEntregaUrl")),
             DevolucionLimite = reader.GetDateTime(reader.GetOrdinal("DevolucionLimite")),
             MinutosAtraso = reader.GetInt32(reader.GetOrdinal("MinutosAtraso"))
            };

        }
        return null;

    }

    public async Task<DevolucionRegistroRespuestaDto> ConfirmarDevolucionAsync(int idSolicitud, int idEncargado, DevolucionRegistroDto modelo)
    {
        using var conexion = new SqlConnection(_cadenaConexion);

        using var comando = new SqlCommand("usp_ConfirmarDevolucion", conexion);

        comando.CommandType = CommandType.StoredProcedure;
        comando.Parameters.Add("@IdSolicitud" , SqlDbType.Int).Value = idSolicitud;
        comando.Parameters.Add("@IdEncargado" , SqlDbType.Int).Value = idEncargado;
        comando.Parameters.Add("@AccesoriosRecibidos", SqlDbType.NVarChar, 300).Value = modelo.AccesoriosRecibidos.Trim();
        comando.Parameters.Add("@CondicionDevolucion", SqlDbType.NVarChar, 300).Value = modelo.CondicionDevolucion.Trim();
        comando.Parameters.Add("@DanoNuevo" , SqlDbType.Bit).Value = modelo.DanoNuevo;
        comando.Parameters.Add("@AccesorioFaltante", SqlDbType.Bit).Value = modelo.AccesorioFaltante;
        comando.Parameters.Add("@DanoAfectaFuncionamiento", SqlDbType.Bit).Value = modelo.DanoAfectaFuncionamiento;
        comando.Parameters.Add("@Observacion", SqlDbType.NVarChar, 500).Value = (object?)modelo.Observacion ?? DBNull.Value;
        comando.Parameters.Add("@FotoUrl", SqlDbType.NVarChar, 300).Value = (object?)modelo.FotoUrl ?? DBNull.Value;

        await conexion.OpenAsync();

        using var reader = await comando.ExecuteReaderAsync();
        if (!await reader.ReadAsync())
        {
            throw new InvalidOperationException("El campo de resumen no se recibio reviselo");
        
        }

        return new DevolucionRegistroRespuestaDto
        {
            IdPrestamo = reader.GetInt32(reader.GetOrdinal("IdPrestamo")),
            MinutosAtraso = reader.GetInt32(reader.GetOrdinal("MinutosAtraso")),
            IncidenciasRegistradas = reader.GetInt32(reader.GetOrdinal("IncidenciasRegistradas"))
        };


    }

    public async Task<DevolucionesPaginadasDto>
    ListarDevolucionesPaginadasAsync( string? busqueda,bool soloVencidos,int pagina,int registrosPorPagina)
    {
        var lista = new List<DevolucionListadoDto>();

        int totalRegistros = 0;

        using var conexion = new SqlConnection(_cadenaConexion);

        using var comando =  new SqlCommand("usp_ListarDevolucionesPendientes",conexion);

        comando.CommandType = CommandType.StoredProcedure;

        comando.Parameters.Add(
            "@Busqueda", SqlDbType.NVarChar, 100).Value = (object?)busqueda ?? DBNull.Value;

        comando.Parameters.Add( "@SoloVencidos", SqlDbType.Bit ).Value = soloVencidos;

        comando.Parameters.Add( "@Pagina", SqlDbType.Int).Value = pagina;

        comando.Parameters.Add( "@RegistrosPorPagina", SqlDbType.Int).Value = registrosPorPagina;

        await conexion.OpenAsync();

        using (var reader = await comando.ExecuteReaderAsync())
        {
            while (await reader.ReadAsync())
            {
                totalRegistros = reader.GetInt32(reader.GetOrdinal("TotalRegistros"));

                lista.Add(new DevolucionListadoDto
                {
                    IdSolicitud = reader.GetInt32(reader.GetOrdinal("IdSolicitud")),

                    CodigoSolicitud = reader.GetString(reader.GetOrdinal("CodigoSolicitud")),

                    Solicitante = reader.GetString(reader.GetOrdinal("Solicitante")),

                    Modelo = reader.GetString(reader.GetOrdinal("Modelo")),

                    CodigoInventario = reader.IsDBNull(reader.GetOrdinal("CodigoInventario"))? null: reader.GetString(reader.GetOrdinal("CodigoInventario")),

                    DevolucionLimite = reader.GetDateTime( reader.GetOrdinal("DevolucionLimite")),

                    EstaVencida = reader.GetBoolean(reader.GetOrdinal("EstaVencida")),

                    MinutosAtraso = reader.GetInt32(reader.GetOrdinal("MinutosAtraso"))
                });
            }
        }

        if (lista.Count == 0 && pagina > 1)
        {
            comando.Parameters["@Pagina"].Value = 1;
            comando.Parameters["@RegistrosPorPagina"].Value = 1;

            using var reader = await comando.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                totalRegistros = reader.GetInt32(reader.GetOrdinal("TotalRegistros"));
            }
        }

        return new DevolucionesPaginadasDto
        {
            Pagina = pagina,

            RegistrosPorPagina = registrosPorPagina,

            TotalRegistros = totalRegistros,

            TotalPaginas = (int)Math.Ceiling((double)totalRegistros / registrosPorPagina),

            Datos = lista
        };
    }


}
