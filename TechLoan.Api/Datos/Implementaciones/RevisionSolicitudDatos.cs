using System.Data;
using Microsoft.Data.SqlClient;
using TechLoan.Api.Models;
using TechLoan.Api.Datos.Interfaces;

namespace TechLoan.Api.Datos.Implementaciones;

public class RevisionSolicitudDatos(IConfiguration configuration, ISolicitudDatos solicitudDatos) : IRevisionSolicitudDatos
{
    private readonly string _cadenaConexion = configuration.GetConnectionString("TechLoan")!;

    public async Task<RevisionPaginadaDto> ListarSolicitudesAsync(string? busqueda, byte? estado, int pagina, int registrosPorPagina)
    {
        var lista = new List<RevisionListadoDto>();
        int totalRegistros = 0;
        using var conexion = new SqlConnection(_cadenaConexion);
        using var comando = new SqlCommand("usp_ListarSolicitudes", conexion);
        comando.CommandType = CommandType.StoredProcedure;
        comando.Parameters.Add("@Busqueda", SqlDbType.NVarChar, 100).Value = (object?)busqueda ?? DBNull.Value;
        comando.Parameters.Add("@Estado", SqlDbType.TinyInt).Value = (object?)estado ?? DBNull.Value;
        comando.Parameters.Add("@Pagina", SqlDbType.Int).Value = pagina;
        comando.Parameters.Add("@RegistrosPorPagina", SqlDbType.Int).Value = registrosPorPagina;
        await conexion.OpenAsync();
        using var reader = await comando.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            totalRegistros = reader.GetInt32(reader.GetOrdinal("TotalRegistros"));
            lista.Add(new RevisionListadoDto
            {
                IdSolicitud = reader.GetInt32(reader.GetOrdinal("IdSolicitud")),
                CodigoSolicitud = reader.GetString(reader.GetOrdinal("CodigoSolicitud")),
                Solicitante = reader.GetString(reader.GetOrdinal("Solicitante")),
                Modelo = reader.GetString(reader.GetOrdinal("Modelo")),
                FechaRegistro = reader.GetDateTime(reader.GetOrdinal("FechaRegistro")),
                RecojoProgramado = reader.GetDateTime(reader.GetOrdinal("RecojoProgramado")),
                DevolucionLimite = reader.GetDateTime(reader.GetOrdinal("DevolucionLimite")),
                Estado = reader.GetByte(reader.GetOrdinal("Estado")),
                EstaVencida = reader.GetBoolean(reader.GetOrdinal("EstaVencida"))
            });
        }
        return new RevisionPaginadaDto
        {
            Pagina = pagina,
            RegistrosPorPagina = registrosPorPagina,
            TotalRegistros = totalRegistros,
            TotalPaginas = (int)Math.Ceiling((double)totalRegistros / registrosPorPagina),
            Datos = lista
        };
    }

    public async Task<List<UnidadDisponibleDto>> ListarUnidadesDisponiblesAsync(int idSolicitud)
    {
        var lista = new List<UnidadDisponibleDto>();
        using var conexion = new SqlConnection(_cadenaConexion);
        using var comando = new SqlCommand("usp_ListarUnidadesDisponibles", conexion);
        comando.CommandType = CommandType.StoredProcedure;
        comando.Parameters.Add("@IdSolicitud", SqlDbType.Int).Value = idSolicitud;
        await conexion.OpenAsync();
        using var reader = await comando.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            lista.Add(new UnidadDisponibleDto
            {
                IdEquipo = reader.GetInt32(reader.GetOrdinal("IdEquipo")),
                CodigoInventario = reader.GetString(reader.GetOrdinal("CodigoInventario")),
                Ubicacion = reader.GetString(reader.GetOrdinal("Ubicacion"))
            });
        }
        return lista;
    }

    public async Task AprobarSolicitudAsync(int idSolicitud, AprobarSolicitudDto modelo, int idEncargado)
    {
        using var conexion = new SqlConnection(_cadenaConexion);
        using var comando = new SqlCommand("usp_AprobarSolicitud", conexion);
        comando.CommandType = CommandType.StoredProcedure;
        comando.Parameters.Add("@IdSolicitud", SqlDbType.Int).Value = idSolicitud;
        comando.Parameters.Add("@IdEquipo", SqlDbType.Int).Value = modelo.IdEquipo;
        comando.Parameters.Add("@LugarRecojo", SqlDbType.NVarChar, 100).Value = modelo.LugarRecojo;
        comando.Parameters.Add("@IdEncargado", SqlDbType.Int).Value = idEncargado;
        await conexion.OpenAsync();
        await comando.ExecuteNonQueryAsync();
    }

    public async Task RechazarSolicitudAsync(int idSolicitud, string motivo, int idEncargado)
    {
        using var conexion = new SqlConnection(_cadenaConexion);
        using var comando = new SqlCommand("usp_RechazarSolicitud", conexion);
        comando.CommandType = CommandType.StoredProcedure;
        comando.Parameters.Add("@IdSolicitud", SqlDbType.Int).Value = idSolicitud;
        comando.Parameters.Add("@Motivo", SqlDbType.NVarChar, 300).Value = motivo;
        comando.Parameters.Add("@IdEncargado", SqlDbType.Int).Value = idEncargado;
        await conexion.OpenAsync();
        await comando.ExecuteNonQueryAsync();
    }

    public Task<DetalleSolicitudDto?> ObtenerDetalleAsync(int idSolicitud)
    {
         return solicitudDatos.ObtenerDetalleSolicitudAsync(idSolicitud, null);
    }
}