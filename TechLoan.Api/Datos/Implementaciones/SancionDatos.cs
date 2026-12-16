using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using System.Data;
using TechLoan.Api.Datos.Interfaces;
using TechLoan.Api.Models;

namespace TechLoan.Api.Datos.Implementaciones;

public class SancionDatos(IConfiguration configuration) : ISancionDatos
{

    private readonly string _cadenaConexion = configuration.GetConnectionString("TechLoan")!;

    public async Task<int> RegistrarSancionAsync(SancionRegistroDto modelo, int idAdministrador)
    {
        using var conexion = new SqlConnection(_cadenaConexion);

        using var comando = new SqlCommand("usp_AplicarSancion", conexion);

        comando.CommandType = CommandType.StoredProcedure;

        comando.Parameters.Add("@IdIncidencia", SqlDbType.Int).Value = modelo.IdIncidencia;

        comando.Parameters.Add("@Tipo", SqlDbType.TinyInt).Value = modelo.Tipo;

        comando.Parameters.Add("@Motivo", SqlDbType.NVarChar, 300).Value = modelo.Motivo.Trim();

        comando.Parameters.Add("@Dias", SqlDbType.Int).Value = (object?)modelo.Dias ?? DBNull.Value;

        comando.Parameters.Add("@IdAdministrador", SqlDbType.Int).Value = idAdministrador;

        await conexion.OpenAsync();

        var resultado = await comando.ExecuteScalarAsync();

        if(resultado == null || resultado == DBNull.Value)
        {
            throw new InvalidOperationException("no se recibio el id de la sancion");
        }
        return Convert.ToInt32(resultado);
    }
    public async Task<SancionesPaginadasDto> ListarSancionesAsync( string? busqueda,byte? estado,int pagina,int registrosPorPagina)
    {
    var lista = new List<SancionListadoDto>();

        int totalRegistros = 0;
        using var conexion = new SqlConnection(_cadenaConexion);

        using var comando = new SqlCommand("usp_ListarSanciones", conexion);

        comando.CommandType = CommandType.StoredProcedure;

        comando.Parameters.Add("@Busqueda", SqlDbType.NVarChar, 100).Value = (object?)busqueda ?? DBNull.Value;

        comando.Parameters.Add("@Estado", SqlDbType.TinyInt).Value = (object?)estado ?? DBNull.Value;

        comando.Parameters.Add("@Pagina", SqlDbType.Int).Value = pagina;

        comando.Parameters.Add("@RegistrosPorPagina", SqlDbType.Int ).Value = registrosPorPagina;

        await conexion.OpenAsync();

        using var reader = await comando.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            totalRegistros = reader.GetInt32(reader.GetOrdinal("TotalRegistros"));

            lista.Add(new SancionListadoDto
            {
                IdSancion = reader.GetInt32(reader.GetOrdinal("IdSancion")),

                Usuario = reader.GetString(reader.GetOrdinal("Usuario")),

                CodigoSolicitud = reader.GetString(reader.GetOrdinal("CodigoSolicitud")),

                Tipo = reader.GetByte(reader.GetOrdinal("Tipo")),

                Motivo = reader.GetString(reader.GetOrdinal("Motivo")),

                FechaInicio = reader.GetDateTime( reader.GetOrdinal("FechaInicio")),

                FechaFin = reader.IsDBNull(reader.GetOrdinal("FechaFin"))? null: reader.GetDateTime(reader.GetOrdinal("FechaFin")),

                EstadoSancion = reader.GetByte(reader.GetOrdinal("EstadoSancion"))
            });
        }

        return new SancionesPaginadasDto
        {
            Pagina = pagina,

            RegistrosPorPagina = registrosPorPagina,

            TotalRegistros = totalRegistros,

            TotalPaginas = (int)Math.Ceiling((double)totalRegistros / registrosPorPagina),

            Datos = lista
        };
    }

    public async Task<SancionDetalleDto?> ObtenerSancionAsync(int idSancion)
    {
        using var conexion = new SqlConnection(_cadenaConexion);

        using var comando = new SqlCommand("usp_ObtenerDetalleSancion", conexion);
        comando.CommandType = CommandType.StoredProcedure;

        comando.Parameters.Add("@IdSancion", SqlDbType.Int).Value = idSancion;

        await conexion.OpenAsync();

        using var reader = await comando.ExecuteReaderAsync();

        if(!await reader.ReadAsync())
        {
            return null;
        }

        return new SancionDetalleDto
        {
            IdSancion = reader.GetInt32(reader.GetOrdinal("IdSancion")),

            IdIncidencia = reader.GetInt32(reader.GetOrdinal("IdIncidencia")),

            IdPersona = reader.GetInt32( reader.GetOrdinal("IdPersona")),

            Usuario = reader.GetString(reader.GetOrdinal("Usuario")),

            Tipo = reader.GetByte(reader.GetOrdinal("Tipo")),

            Motivo = reader.GetString(reader.GetOrdinal("Motivo")),

            FechaInicio = reader.GetDateTime(reader.GetOrdinal("FechaInicio")),

            FechaFin = reader.IsDBNull(reader.GetOrdinal("FechaFin"))? null: reader.GetDateTime( reader.GetOrdinal("FechaFin")),

            FechaAnulacion = reader.IsDBNull(reader.GetOrdinal("FechaAnulacion"))? null: reader.GetDateTime( reader.GetOrdinal("FechaAnulacion")),

            MotivoAnulacion = reader.IsDBNull(reader.GetOrdinal("MotivoAnulacion"))? null: reader.GetString( reader.GetOrdinal("MotivoAnulacion")),

            EstadoSancion = reader.GetByte(reader.GetOrdinal("EstadoSancion")),

            IdSolicitud = reader.GetInt32(reader.GetOrdinal("IdSolicitud")),

            CodigoSolicitud = reader.GetString(reader.GetOrdinal("CodigoSolicitud"))

        };
    }

    public async Task AnularSancionAsync(int idSancion, SancionAnulacionDto modelo, int idAdministrador)
    {
        using var conexion = new SqlConnection(_cadenaConexion);

        using var comando = new SqlCommand("usp_AnularSancion", conexion);
        comando.CommandType = CommandType.StoredProcedure;

        comando.Parameters.Add("@IdSancion", SqlDbType.Int).Value = idSancion;

        comando.Parameters.Add("@Motivo", SqlDbType.NVarChar, 300).Value = modelo.Motivo.Trim();

        comando.Parameters.Add("@IdAdministrador", SqlDbType.Int).Value = idAdministrador;

        await conexion.OpenAsync();

        await comando.ExecuteNonQueryAsync();

    }


}
