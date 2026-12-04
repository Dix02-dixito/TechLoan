using System.Data;
using Microsoft.Data.SqlClient;
using TechLoan.Api.Models;

namespace TechLoan.Api.Repositorio;

public interface ICuentaRepository
{
    Task<CuentaLogin?> ObtenerCuentaLoginAsync(string correo);
}

public class CuentaRepository : ICuentaRepository
{
    private readonly string _cadena;

    public CuentaRepository(IConfiguration configuration)
    {
        _cadena = configuration.GetConnectionString("TechLoan")
            ?? throw new InvalidOperationException("Falta la cadena de conexión 'TechLoan'.");
    }

    public async Task<CuentaLogin?> ObtenerCuentaLoginAsync(string correo)
    {
        using var cn = new SqlConnection(_cadena);
        using var cmd = new SqlCommand("usp_ObtenerCuentaLogin", cn)
        {
            CommandType = CommandType.StoredProcedure
        };
        cmd.Parameters.AddWithValue("@Correo", correo);

        await cn.OpenAsync();
        using var dr = await cmd.ExecuteReaderAsync();
        if (!await dr.ReadAsync()) return null;

        return new CuentaLogin
        {
            IdCuenta = dr.GetInt32(dr.GetOrdinal("IdCuenta")),
            IdPersona = dr.GetInt32(dr.GetOrdinal("IdPersona")),
            Rol = (RolUsuario)dr.GetByte(dr.GetOrdinal("Rol")),
            ContrasenaHash = dr.GetString(dr.GetOrdinal("ContrasenaHash")),
            DebeCambiarContrasena = dr.GetBoolean(dr.GetOrdinal("DebeCambiarContrasena")),
            Nombres = dr.GetString(dr.GetOrdinal("Nombres")),
            Apellidos = dr.GetString(dr.GetOrdinal("Apellidos"))
        };
    }
}