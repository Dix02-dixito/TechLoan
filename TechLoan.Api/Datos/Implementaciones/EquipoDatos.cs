using System.Data;
using Microsoft.Data.SqlClient;
using TechLoan.Api.Models;
using TechLoan.Api.Datos.Interfaces;

namespace TechLoan.Api.Datos.Implementaciones;

public class EquipoDatos(IConfiguration configuration) : IEquipoDatos
{
    private readonly string _cadenaConexion = configuration.GetConnectionString("TechLoan")!;

    public async Task<EquiposPaginadosDto> ListarEquiposAsync(string? busqueda, int? idCategoria, string? estadoActual,
                                                                int pagina, int registrosPorPagina)
    {
        var lista = new List<EquipoListadoDto>();
        int totalRegistros = 0;
        using var conexion = new SqlConnection(_cadenaConexion);
        using var comando = new SqlCommand("usp_ListarEquipos", conexion);
        comando.CommandType = CommandType.StoredProcedure;
        comando.Parameters.Add("@Busqueda", SqlDbType.NVarChar, 100).Value = (object?)busqueda ?? DBNull.Value;
        comando.Parameters.Add("@IdCategoria", SqlDbType.Int).Value = (object?)idCategoria ?? DBNull.Value;
        comando.Parameters.Add("@EstadoActual", SqlDbType.NVarChar, 20).Value = (object?)estadoActual ?? DBNull.Value;
        comando.Parameters.Add("@Pagina", SqlDbType.Int).Value = pagina;
        comando.Parameters.Add("@RegistrosPorPagina", SqlDbType.Int).Value = registrosPorPagina;
        await conexion.OpenAsync();
        using var reader = await comando.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            totalRegistros = reader.GetInt32(reader.GetOrdinal("TotalRegistros")); //Viene repetido en cada fila.
            lista.Add(new EquipoListadoDto
            {
                IdEquipo = reader.GetInt32(reader.GetOrdinal("IdEquipo")),
                CodigoInventario = reader.GetString(reader.GetOrdinal("CodigoInventario")),
                Modelo = reader.GetString(reader.GetOrdinal("Modelo")),
                Marca = reader.GetString(reader.GetOrdinal("Marca")),
                Categoria = reader.GetString(reader.GetOrdinal("Categoria")),
                Ubicacion = reader.GetString(reader.GetOrdinal("Ubicacion")),
                EstadoTecnico = reader.GetByte(reader.GetOrdinal("EstadoTecnico")),
                EstadoActual = reader.GetString(reader.GetOrdinal("EstadoActual"))
            });
        }
        return new EquiposPaginadosDto
        {
            Pagina = pagina,
            RegistrosPorPagina = registrosPorPagina,
            TotalRegistros = totalRegistros,
            TotalPaginas = (int)Math.Ceiling((double)totalRegistros / registrosPorPagina),
            Datos = lista
        };
    }

    public async Task<EquipoDetalleDto?> ObtenerEquipoAsync(int id)
    {
        using var conexion = new SqlConnection(_cadenaConexion);
        using var comando = new SqlCommand("usp_ObtenerEquipo", conexion);
        comando.CommandType = CommandType.StoredProcedure;
        comando.Parameters.Add("@IdEquipo", SqlDbType.Int).Value = id;
        await conexion.OpenAsync();
        using var reader = await comando.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return new EquipoDetalleDto
            {
                IdEquipo = reader.GetInt32(reader.GetOrdinal("IdEquipo")),
                CodigoInventario = reader.GetString(reader.GetOrdinal("CodigoInventario")),
                Ubicacion = reader.GetString(reader.GetOrdinal("Ubicacion")),
                EstadoTecnico = reader.GetByte(reader.GetOrdinal("EstadoTecnico")),
                EstadoActual = reader.GetString(reader.GetOrdinal("EstadoActual")),
                IdModelo = reader.GetInt32(reader.GetOrdinal("IdModelo")),
                Modelo = reader.GetString(reader.GetOrdinal("Modelo")),
                Marca = reader.GetString(reader.GetOrdinal("Marca")),
                FotoUrl = reader.IsDBNull(reader.GetOrdinal("FotoUrl")) ? null : reader.GetString(reader.GetOrdinal("FotoUrl")),
                Accesorios = reader.IsDBNull(reader.GetOrdinal("Accesorios")) ? null : reader.GetString(reader.GetOrdinal("Accesorios")),
                Categoria = reader.GetString(reader.GetOrdinal("Categoria"))
            };
        }
        return null;
    }

    public async Task<int> RegistrarEquipoAsync(EquipoRegistroDto modelo)
    {
        using var conexion = new SqlConnection(_cadenaConexion);
        using var comando = new SqlCommand("usp_RegistrarEquipo", conexion);
        comando.CommandType = CommandType.StoredProcedure;
        comando.Parameters.Add("@IdModelo", SqlDbType.Int).Value = modelo.IdModelo;
        comando.Parameters.Add("@CodigoInventario", SqlDbType.NVarChar, 20).Value = modelo.CodigoInventario;
        comando.Parameters.Add("@Ubicacion", SqlDbType.NVarChar, 100).Value = modelo.Ubicacion;
        await conexion.OpenAsync();
        var resultado = await comando.ExecuteScalarAsync();
        return Convert.ToInt32(resultado);
    }

    public async Task ActualizarEquipoAsync(int id, EquipoActualizacionDto modelo)
    {
        using var conexion = new SqlConnection(_cadenaConexion);
        using var comando = new SqlCommand("usp_ActualizarEquipo", conexion);
        comando.CommandType = CommandType.StoredProcedure;
        comando.Parameters.Add("@IdEquipo", SqlDbType.Int).Value = id;
        comando.Parameters.Add("@IdModelo", SqlDbType.Int).Value = modelo.IdModelo;
        comando.Parameters.Add("@Ubicacion", SqlDbType.NVarChar, 100).Value = modelo.Ubicacion;
        await conexion.OpenAsync();
        await comando.ExecuteNonQueryAsync();
    }

    public async Task CambiarEstadoTecnicoAsync(int id, byte estadoTecnico)
    {
        using var conexion = new SqlConnection(_cadenaConexion);
        using var comando = new SqlCommand("usp_CambiarEstadoTecnico", conexion);
        comando.CommandType = CommandType.StoredProcedure;
        comando.Parameters.Add("@IdEquipo", SqlDbType.Int).Value = id;
        comando.Parameters.Add("@EstadoTecnico", SqlDbType.TinyInt).Value = estadoTecnico;
        await conexion.OpenAsync();
        await comando.ExecuteNonQueryAsync();
    }
}