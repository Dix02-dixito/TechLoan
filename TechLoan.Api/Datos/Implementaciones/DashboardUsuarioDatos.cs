using Microsoft.Data.SqlClient;
using System.Data;
using TechLoan.Api.Datos.Interfaces;
using TechLoan.Api.Models;

namespace TechLoan.Api.Datos.Implementaciones
{
    public class DashboardUsuarioDatos(IConfiguration configuration)
        : IDashboardUsuarioDatos
    {
        private readonly string _cadenaConexion =
            configuration.GetConnectionString("TechLoan")!;

        public async Task<DashboardUsuarioDto> ObtenerDashboardAsync(int idPersona)
        {
            var dashboard = new DashboardUsuarioDto();

            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand("usp_DashboardUsuario", conexion);

            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add("@IdPersona", SqlDbType.Int).Value = idPersona;

            await conexion.OpenAsync();

            using var reader = await comando.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                dashboard.EnRevision =
                    reader.GetInt32(reader.GetOrdinal("EnRevision"));

                dashboard.PorRecoger =
                    reader.GetInt32(reader.GetOrdinal("PorRecoger"));

                dashboard.PrestamosActivos =
                    reader.GetInt32(reader.GetOrdinal("PrestamosActivos"));
            }

            if (await reader.NextResultAsync())
            {
                while (await reader.ReadAsync())
                {
                    dashboard.Solicitudes.Add(new SolicitudDashboardDto
                    {
                        IdSolicitud = reader.GetInt32(reader.GetOrdinal("IdSolicitud")),
                        CodigoSolicitud = reader.GetString(reader.GetOrdinal("CodigoSolicitud")),
                        Modelo = reader.GetString(reader.GetOrdinal("Modelo")),
                        CodigoInventario = reader.IsDBNull(reader.GetOrdinal("CodigoInventario"))
                            ? null
                            : reader.GetString(reader.GetOrdinal("CodigoInventario")),
                        RecojoProgramado = reader.GetDateTime(reader.GetOrdinal("RecojoProgramado")),
                        DevolucionLimite = reader.GetDateTime(reader.GetOrdinal("DevolucionLimite")),
                        Estado = reader.GetByte(reader.GetOrdinal("Estado")),
                        EstaVencida = reader.GetBoolean(reader.GetOrdinal("EstaVencida"))
                    });
                }
            }

            if (await reader.NextResultAsync())
            {
                while (await reader.ReadAsync())
                {
                    dashboard.Avisos.Add(new AvisoUsuarioDto
                    {
                        Motivo = reader.GetString(reader.GetOrdinal("Motivo")),
                        HastaCuando = reader.IsDBNull(reader.GetOrdinal("HastaCuando"))
                            ? null
                            : reader.GetDateTime(reader.GetOrdinal("HastaCuando")),
                        Detalle = reader.GetString(reader.GetOrdinal("Detalle"))
                    });
                }
            }

            return dashboard;
        }
    }
}