using System.Data;
using Microsoft.Data.SqlClient;
using TechLoan.Api.Datos.Interfaces;
using TechLoan.Api.Models;

namespace TechLoan.Api.Datos.Implementaciones;

public class CuentaDatos(IConfiguration configuration) : ICuentaDatos
{
    private readonly string _cadenaConexion = configuration.GetConnectionString("TechLoan")!;

    public async Task<CuentaLoginDto?> ObtenerCuentaLoginAsync(string correo)
    {
        using var conexion = new SqlConnection(_cadenaConexion);
        using var comando = new SqlCommand("usp_ObtenerCuentaLogin", conexion);
        comando.CommandType = CommandType.StoredProcedure;
        comando.Parameters.Add("@Correo", SqlDbType.NVarChar, 120).Value = correo;
        await conexion.OpenAsync();
        using var reader = await comando.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return new CuentaLoginDto
            {
                IdCuenta = reader.GetInt32(reader.GetOrdinal("IdCuenta")),
                IdPersona = reader.GetInt32(reader.GetOrdinal("IdPersona")),
                Rol = (RolUsuario)reader.GetByte(reader.GetOrdinal("Rol")),
                ContrasenaHash = reader.GetString(reader.GetOrdinal("ContrasenaHash")),
                DebeCambiarContrasena = reader.GetBoolean(reader.GetOrdinal("DebeCambiarContrasena")),
                Nombres = reader.GetString(reader.GetOrdinal("Nombres")),
                Apellidos = reader.GetString(reader.GetOrdinal("Apellidos"))
            };
        }
        return null;
    }
}