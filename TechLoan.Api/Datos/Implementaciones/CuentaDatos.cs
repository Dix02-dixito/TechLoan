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

    public async Task<PersonaPadronDto> ValidarPadronRegistroAsync(string codigo, string correo)
    {
        using var conexion = new SqlConnection(_cadenaConexion);
        using var comando = new SqlCommand("usp_ValidarPadronRegistro", conexion);
        comando.CommandType = CommandType.StoredProcedure;
        comando.Parameters.Add("@Codigo", SqlDbType.NVarChar, 20).Value = codigo;
        comando.Parameters.Add("@Correo", SqlDbType.NVarChar, 120).Value = correo;
        await conexion.OpenAsync();
        using var reader = await comando.ExecuteReaderAsync();
        await reader.ReadAsync();
        return new PersonaPadronDto
        {
            IdPersona = reader.GetInt32(reader.GetOrdinal("IdPersona")),
            Nombres = reader.GetString(reader.GetOrdinal("Nombres")),
            Apellidos = reader.GetString(reader.GetOrdinal("Apellidos")),
            CorreoInstitucional = reader.GetString(reader.GetOrdinal("CorreoInstitucional")),
            TipoPersona = reader.GetByte(reader.GetOrdinal("TipoPersona"))
        };
    }

    public async Task RegistrarCodigoVerificacionAsync(int idPersona, byte proposito, string codigoHash)
    {
        using var conexion = new SqlConnection(_cadenaConexion);
        using var comando = new SqlCommand("usp_RegistrarCodigoVerificacion", conexion);
        comando.CommandType = CommandType.StoredProcedure;
        comando.Parameters.Add("@IdPersona", SqlDbType.Int).Value = idPersona;
        comando.Parameters.Add("@Proposito", SqlDbType.TinyInt).Value = proposito;
        comando.Parameters.Add("@CodigoHash", SqlDbType.NVarChar, 200).Value = codigoHash;
        await conexion.OpenAsync();
        await comando.ExecuteNonQueryAsync();
    }

    public async Task<(bool Valido, int IntentosFallidos)> VerificarCodigoAsync(int idPersona, byte proposito, string codigoHash)
    {
        using var conexion = new SqlConnection(_cadenaConexion);
        using var comando = new SqlCommand("usp_VerificarCodigo", conexion);
        comando.CommandType = CommandType.StoredProcedure;
        comando.Parameters.Add("@IdPersona", SqlDbType.Int).Value = idPersona;
        comando.Parameters.Add("@Proposito", SqlDbType.TinyInt).Value = proposito;
        comando.Parameters.Add("@CodigoHash", SqlDbType.NVarChar, 200).Value = codigoHash;
        await conexion.OpenAsync();
        using var reader = await comando.ExecuteReaderAsync();
        await reader.ReadAsync();
        return (reader.GetBoolean(reader.GetOrdinal("Valido")), reader.GetByte(reader.GetOrdinal("IntentosFallidos")));
    }

    public async Task<int> CrearCuentaAsync(int idPersona, string contrasenaHash)
    {
        using var conexion = new SqlConnection(_cadenaConexion);
        using var comando = new SqlCommand("usp_CrearCuenta", conexion);
        comando.CommandType = CommandType.StoredProcedure;
        comando.Parameters.Add("@IdPersona", SqlDbType.Int).Value = idPersona;
        comando.Parameters.Add("@ContrasenaHash", SqlDbType.NVarChar, 200).Value = contrasenaHash;
        await conexion.OpenAsync();
        var resultado = await comando.ExecuteScalarAsync();
        return Convert.ToInt32(resultado);
    }

    public async Task CambiarContrasenaAsync(int idCuenta, string nuevaContrasenaHash)
    {
        using var conexion = new SqlConnection(_cadenaConexion);
        using var comando = new SqlCommand("usp_CambiarContrasena", conexion);
        comando.CommandType = CommandType.StoredProcedure;
        comando.Parameters.Add("@IdCuenta", SqlDbType.Int).Value = idCuenta;
        comando.Parameters.Add("@NuevaContrasenaHash", SqlDbType.NVarChar, 200).Value = nuevaContrasenaHash;
        await conexion.OpenAsync();
        await comando.ExecuteNonQueryAsync();
    }

    public async Task<CuentaLoginDto?> ObtenerCuentaPorIdAsync(int idCuenta)
    {
        using var conexion = new SqlConnection(_cadenaConexion);
        using var comando = new SqlCommand("usp_ObtenerCuentaPorId", conexion);
        comando.CommandType = CommandType.StoredProcedure;
        comando.Parameters.Add("@IdCuenta", SqlDbType.Int).Value = idCuenta;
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