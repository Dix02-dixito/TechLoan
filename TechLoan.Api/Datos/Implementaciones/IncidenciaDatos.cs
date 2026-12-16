using Microsoft.Data.SqlClient;
using System.Data;
using TechLoan.Api.Datos.Interfaces;
using TechLoan.Api.Models;


namespace TechLoan.Api.Datos.Implementaciones;

public class IncidenciaDatos(IConfiguration configuration) : IIncidenciaDatos
{
    private readonly string _cadenaConexion = configuration.GetConnectionString("TechLoan")!;

    public async Task<List<IncidenciaListadoDto>>
    ListarIncidenciasAsync( int pagina, int registrosPorPagina)
    {
        var resultado =  await ListarIncidenciasPaginadasAsync(null,null, pagina,registrosPorPagina);

        return resultado.Datos;
    }

    public async Task<IncidenciaDetalleDto?> ObtenerIncidenciaAsync(
     int idIncidencia)
    {
        using var conexion =
            new SqlConnection(_cadenaConexion);

        using var comando =
            new SqlCommand("usp_ObtenerDetalleIncidencia", conexion);

        comando.CommandType = CommandType.StoredProcedure;

        comando.Parameters.Add(
            "@IdIncidencia", SqlDbType.Int
        ).Value = idIncidencia;

        await conexion.OpenAsync();

        try
        {
            using var reader = await comando.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
                return null;

            var detalle = new IncidenciaDetalleDto
            {
                IdIncidencia = reader.GetInt32(reader.GetOrdinal("IdIncidencia")),

                Tipo = reader.GetByte(reader.GetOrdinal("Tipo")),

                FechaRegistro = reader.GetDateTime(reader.GetOrdinal("FechaRegistro")),

                Observacion = reader.IsDBNull(reader.GetOrdinal("Observacion")) ? null : reader.GetString( reader.GetOrdinal("Observacion")),

                FotoUrl = reader.IsDBNull(reader.GetOrdinal("FotoUrl")) ? null : reader.GetString(reader.GetOrdinal("FotoUrl")),

                Estado = reader.GetByte(reader.GetOrdinal("Estado")),

                FechaRevision = reader.IsDBNull(reader.GetOrdinal("FechaRevision"))? null : reader.GetDateTime(reader.GetOrdinal("FechaRevision")),

                IdSolicitud = reader.GetInt32(reader.GetOrdinal("IdSolicitud")),

                CodigoSolicitud = reader.GetString(reader.GetOrdinal("CodigoSolicitud")),

                IdSolicitante = reader.GetInt32(reader.GetOrdinal("IdSolicitante")),

                Solicitante = reader.GetString(reader.GetOrdinal("Solicitante")),

                Modelo = reader.GetString(reader.GetOrdinal("Modelo")),

                CodigoInventario = reader.IsDBNull(reader.GetOrdinal("CodigoInventario")) ? null: reader.GetString(reader.GetOrdinal("CodigoInventario")),

                CondicionEntrega = reader.GetString(reader.GetOrdinal("CondicionEntrega")),

                CondicionDevolucion = reader.IsDBNull(reader.GetOrdinal("CondicionDevolucion")) ? null: reader.GetString(reader.GetOrdinal("CondicionDevolucion"))

            };

            if (await reader.NextResultAsync())
            {
                while (await reader.ReadAsync())
                {
                    detalle.Sanciones.Add(new SancionRelacionadaDto
                    {
                        IdSancion = reader.GetInt32(reader.GetOrdinal("IdSancion")),

                        Tipo = reader.GetByte(reader.GetOrdinal("Tipo")),

                        Motivo = reader.GetString(reader.GetOrdinal("Motivo")),

                        FechaInicio = reader.GetDateTime(reader.GetOrdinal("FechaInicio")),

                        FechaFin = reader.IsDBNull(reader.GetOrdinal("FechaFin"))? null: reader.GetDateTime(reader.GetOrdinal("FechaFin")),

                        EstadoSancion = reader.GetByte(reader.GetOrdinal("EstadoSancion")),

                        FechaAnulacion = reader.IsDBNull(reader.GetOrdinal("FechaAnulacion"))? null: reader.GetDateTime(reader.GetOrdinal("FechaAnulacion")),

                        MotivoAnulacion = reader.IsDBNull(reader.GetOrdinal("MotivoAnulacion"))? null: reader.GetString(reader.GetOrdinal("MotivoAnulacion"))

                    });
                }

            }
            return detalle;

        }
        catch (SqlException ex) when (ex.Number == 50407)
        {
            return null;
        }
    }

    public async Task MarcarIncidenciaRevisadaAsync(int idIncidencia, int idAdministrador)
        {
            using var conexion = new SqlConnection(_cadenaConexion);

            using var comando = new SqlCommand("usp_MarcarIncidenciaRevisada", conexion);

            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.Add("@IdIncidencia", SqlDbType.Int).Value = idIncidencia;
            comando.Parameters.Add("@IdAdministrador", SqlDbType.Int).Value = idAdministrador;

            await conexion.OpenAsync();
            await comando.ExecuteNonQueryAsync();
        }
    public async Task<IncidenciasPaginadasDto>
    ListarIncidenciasPaginadasAsync( string? busqueda,byte? estado,int pagina, int registrosPorPagina)
    {
        var lista = new List<IncidenciaListadoDto>();

        int totalRegistros = 0;

        using var conexion = new SqlConnection(_cadenaConexion);

        using var comando =  new SqlCommand("usp_ListarIncidencias", conexion);

        comando.CommandType = CommandType.StoredProcedure;

        comando.Parameters.Add( "@Estado", SqlDbType.TinyInt ).Value = (object?)estado ?? DBNull.Value;

        comando.Parameters.Add( "@Busqueda", SqlDbType.NVarChar, 100).Value = (object?)busqueda ?? DBNull.Value;

        comando.Parameters.Add("@Pagina", SqlDbType.Int).Value = pagina;

        comando.Parameters.Add("@RegistrosPorPagina", SqlDbType.Int).Value = registrosPorPagina;

        await conexion.OpenAsync();

        using (var reader = await comando.ExecuteReaderAsync())
        {
            while (await reader.ReadAsync())
            {
                totalRegistros = reader.GetInt32( reader.GetOrdinal("TotalRegistros"));

                lista.Add(new IncidenciaListadoDto
                {
                    IdIncidencia = reader.GetInt32(reader.GetOrdinal("IdIncidencia")),

                    Tipo = reader.GetByte(reader.GetOrdinal("Tipo")),

                    FechaRegistro = reader.GetDateTime(  reader.GetOrdinal("FechaRegistro")),

                    Estado = reader.GetByte( reader.GetOrdinal("Estado")),

                    CodigoSolicitud = reader.GetString(  reader.GetOrdinal("CodigoSolicitud")),

                    Solicitante = reader.GetString( reader.GetOrdinal("Solicitante")),

                    Modelo = reader.GetString(reader.GetOrdinal("Modelo")),

                    CodigoInventario = reader.IsDBNull(
                        reader.GetOrdinal("CodigoInventario")) ? null : reader.GetString( reader.GetOrdinal("CodigoInventario"))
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
                totalRegistros = reader.GetInt32(  reader.GetOrdinal("TotalRegistros"));
            }
        }

        return new IncidenciasPaginadasDto
        {
            Pagina = pagina,

            RegistrosPorPagina = registrosPorPagina,

            TotalRegistros = totalRegistros,

            TotalPaginas = (int)Math.Ceiling(
                (double)totalRegistros / registrosPorPagina),

            Datos = lista
        };
    }

}
