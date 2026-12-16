using System.Data;
using Microsoft.Data.SqlClient;
using TechLoan.Api.Models;
using TechLoan.Api.Datos.Interfaces;

namespace TechLoan.Api.Datos.Implementaciones;

public class EntregaDatos(IConfiguration configuration) : IEntregaDatos
{
    private readonly string _cadenaConexion = configuration.GetConnectionString("TechLoan")!;

    public async Task<EntregasPaginadasDto> ListarPendientesAsync(string? busqueda, int pagina, int registrosPorPagina)
    {
        var lista = new List<EntregaPendienteDto>();
        int totalRegistros = 0;
        using var conexion = new SqlConnection(_cadenaConexion);
        using var comando = new SqlCommand("usp_ListarEntregasPendientes", conexion);
        comando.CommandType = CommandType.StoredProcedure;
        comando.Parameters.Add("@Busqueda", SqlDbType.NVarChar, 100).Value = (object?)busqueda ?? DBNull.Value;
        comando.Parameters.Add("@Pagina", SqlDbType.Int).Value = pagina;
        comando.Parameters.Add("@RegistrosPorPagina", SqlDbType.Int).Value = registrosPorPagina;
        await conexion.OpenAsync();
        using var reader = await comando.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            totalRegistros = reader.GetInt32(reader.GetOrdinal("TotalRegistros")); //Viene repetido en cada fila.
            lista.Add(new EntregaPendienteDto
            {
                IdSolicitud = reader.GetInt32(reader.GetOrdinal("IdSolicitud")),
                CodigoSolicitud = reader.GetString(reader.GetOrdinal("CodigoSolicitud")),
                Solicitante = reader.GetString(reader.GetOrdinal("Solicitante")),
                Modelo = reader.GetString(reader.GetOrdinal("Modelo")),
                CodigoInventario = reader.IsDBNull(reader.GetOrdinal("CodigoInventario")) ? null : reader.GetString(reader.GetOrdinal("CodigoInventario")),
                RecojoProgramado = reader.GetDateTime(reader.GetOrdinal("RecojoProgramado")),
                DevolucionLimite = reader.GetDateTime(reader.GetOrdinal("DevolucionLimite")),
                LugarRecojo = reader.IsDBNull(reader.GetOrdinal("LugarRecojo")) ? null : reader.GetString(reader.GetOrdinal("LugarRecojo"))
            });
        }
        return new EntregasPaginadasDto
        {
            Pagina = pagina,
            RegistrosPorPagina = registrosPorPagina,
            TotalRegistros = totalRegistros,
            TotalPaginas = (int)Math.Ceiling((double)totalRegistros / registrosPorPagina),
            Datos = lista
        };
    }

    public async Task<int> ConfirmarEntregaAsync(int idSolicitud, ConfirmarEntregaDto modelo, int idEncargado)
    {
        using var conexion = new SqlConnection(_cadenaConexion);
        using var comando = new SqlCommand("usp_ConfirmarEntrega", conexion);
        comando.CommandType = CommandType.StoredProcedure;
        comando.Parameters.Add("@IdSolicitud", SqlDbType.Int).Value = idSolicitud;
        comando.Parameters.Add("@IdEncargado", SqlDbType.Int).Value = idEncargado;
        comando.Parameters.Add("@CondicionEntrega", SqlDbType.NVarChar, 300).Value = modelo.CondicionEntrega;
        comando.Parameters.Add("@AccesoriosEntrega", SqlDbType.NVarChar, 300).Value = (object?)modelo.AccesoriosEntrega ?? DBNull.Value;
        comando.Parameters.Add("@FotoEntregaUrl", SqlDbType.NVarChar, 300).Value = (object?)modelo.FotoEntregaUrl ?? DBNull.Value;
        await conexion.OpenAsync();
        var resultado = await comando.ExecuteScalarAsync(); //El SP devuelve IdPrestamo.
        return Convert.ToInt32(resultado);
    }

    public async Task AnularReservaAsync(int idSolicitud, string motivo, int idEncargado)
    {
        using var conexion = new SqlConnection(_cadenaConexion);
        using var comando = new SqlCommand("usp_AnularReserva", conexion);
        comando.CommandType = CommandType.StoredProcedure;
        comando.Parameters.Add("@IdSolicitud", SqlDbType.Int).Value = idSolicitud;
        comando.Parameters.Add("@Motivo", SqlDbType.NVarChar, 300).Value = motivo;
        comando.Parameters.Add("@IdEncargado", SqlDbType.Int).Value = idEncargado;
        await conexion.OpenAsync();
        await comando.ExecuteNonQueryAsync();
    }
}
