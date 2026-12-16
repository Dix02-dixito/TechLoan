using System.Data;
using Microsoft.Data.SqlClient;
using TechLoan.Api.Models;
using TechLoan.Api.Datos.Interfaces;

namespace TechLoan.Api.Datos.Implementaciones;

public class DashboardGestionDatos(IConfiguration configuration) : IDashboardGestionDatos
{
    private readonly string _cadenaConexion = configuration.GetConnectionString("TechLoan")!;

    public async Task<DashboardEncargadoDto> ObtenerDashboardEncargadoAsync()
    {
        using var conexion = new SqlConnection(_cadenaConexion);
        using var comando = new SqlCommand("usp_DashboardEncargado", conexion);
        comando.CommandType = CommandType.StoredProcedure;
        await conexion.OpenAsync();
        using var reader = await comando.ExecuteReaderAsync();
        await reader.ReadAsync();
        return LeerContadores(reader);
    }

    //El procedimiento devuelve 4 resultados seguidos: contadores de solicitudes, inventario, más pedidos y menos pedidos.
    public async Task<DashboardAdministradorDto> ObtenerDashboardAdministradorAsync()
    {
        var dashboard = new DashboardAdministradorDto();
        using var conexion = new SqlConnection(_cadenaConexion);
        using var comando = new SqlCommand("usp_DashboardAdministrador", conexion);
        comando.CommandType = CommandType.StoredProcedure;
        await conexion.OpenAsync();
        using var reader = await comando.ExecuteReaderAsync();

        await reader.ReadAsync();
        dashboard.Solicitudes = LeerContadores(reader);

        await reader.NextResultAsync();
        await reader.ReadAsync();
        dashboard.EquiposEnInventario = reader.GetInt32(reader.GetOrdinal("EquiposEnInventario"));
        dashboard.EquiposEnMantenimiento = reader.GetInt32(reader.GetOrdinal("EquiposEnMantenimiento"));
        dashboard.IncidenciasPendientes = reader.GetInt32(reader.GetOrdinal("IncidenciasPendientes"));

        await reader.NextResultAsync();
        while (await reader.ReadAsync())
            dashboard.MasPedidos.Add(LeerModeloPedido(reader));

        await reader.NextResultAsync();
        while (await reader.ReadAsync())
            dashboard.MenosPedidos.Add(LeerModeloPedido(reader));

        return dashboard;
    }

    private static DashboardEncargadoDto LeerContadores(SqlDataReader reader) => new()
    {
        EnRevision = reader.GetInt32(reader.GetOrdinal("EnRevision")),
        PorRecoger = reader.GetInt32(reader.GetOrdinal("PorRecoger")),
        PrestamosActivos = reader.GetInt32(reader.GetOrdinal("PrestamosActivos")),
        PrestamosVencidos = reader.GetInt32(reader.GetOrdinal("PrestamosVencidos"))
    };

    private static ModeloPedidoDto LeerModeloPedido(SqlDataReader reader) => new()
    {
        Modelo = reader.GetString(reader.GetOrdinal("Modelo")),
        TotalSolicitudes = reader.GetInt32(reader.GetOrdinal("TotalSolicitudes"))
    };
}