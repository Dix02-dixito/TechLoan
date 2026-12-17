using Microsoft.Data.SqlClient;
using System.Data;
using TechLoan.Api.Datos.Interfaces;
using TechLoan.Api.Models;

namespace TechLoan.Api.Datos.Implementaciones
{
    public class SolicitudDatos(IConfiguration configuration) : ISolicitudDatos
    {
        private readonly string _cadenaConexion =
            configuration.GetConnectionString("TechLoan")!;

        public async Task<(int IdSolicitud, string CodigoSolicitud)> RegistrarSolicitudAsync(
            int idPersona, RegistrarSolicitudDto modelo)
        {
            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand("usp_RegistrarSolicitud", conexion);

            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add("@IdSolicitante", SqlDbType.Int).Value = idPersona;
            comando.Parameters.Add("@IdModelo", SqlDbType.Int).Value = modelo.IdModelo;
            comando.Parameters.Add("@Motivo", SqlDbType.NVarChar, 300).Value = modelo.Motivo;
            comando.Parameters.Add("@RecojoProgramado", SqlDbType.DateTime2).Value =
                modelo.RecojoProgramado;
            comando.Parameters.Add("@DevolucionLimite", SqlDbType.DateTime2).Value =
                modelo.DevolucionLimite;

            await conexion.OpenAsync();

            using var reader = await comando.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return (
                    reader.GetInt32(reader.GetOrdinal("IdSolicitud")),
                    reader.GetString(reader.GetOrdinal("CodigoSolicitud"))
                );
            }

            throw new InvalidOperationException("No se pudo registrar la solicitud.");
        }

        public async Task<SolicitudesPaginadasDto> ListarMisSolicitudesAsync(
            int idPersona, string? busqueda, byte? estado,
            DateTime? desde, DateTime? hasta,
            int pagina, int registrosPorPagina)
        {
            var lista = new List<SolicitudListadoDto>();
            int totalRegistros = 0;

            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand("usp_ListarMisSolicitudes", conexion);

            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add("@IdPersona", SqlDbType.Int).Value = idPersona;
            comando.Parameters.Add("@Busqueda", SqlDbType.NVarChar, 100).Value =
                (object?)busqueda ?? DBNull.Value;
            comando.Parameters.Add("@Estado", SqlDbType.TinyInt).Value =
                (object?)estado ?? DBNull.Value;
            comando.Parameters.Add("@Desde", SqlDbType.DateTime2).Value =
                (object?)desde ?? DBNull.Value;
            comando.Parameters.Add("@Hasta", SqlDbType.DateTime2).Value =
                (object?)hasta ?? DBNull.Value;
            comando.Parameters.Add("@Pagina", SqlDbType.Int).Value = pagina;
            comando.Parameters.Add("@RegistrosPorPagina", SqlDbType.Int).Value =
                registrosPorPagina;

            await conexion.OpenAsync();

            using var reader = await comando.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                totalRegistros = reader.GetInt32(reader.GetOrdinal("TotalRegistros"));

                lista.Add(new SolicitudListadoDto
                {
                    IdSolicitud = reader.GetInt32(reader.GetOrdinal("IdSolicitud")),
                    CodigoSolicitud = reader.GetString(reader.GetOrdinal("CodigoSolicitud")),
                    Modelo = reader.GetString(reader.GetOrdinal("Modelo")),
                    CodigoInventario = reader.IsDBNull(reader.GetOrdinal("CodigoInventario"))
                        ? null
                        : reader.GetString(reader.GetOrdinal("CodigoInventario")),
                    FechaRegistro = reader.GetDateTime(reader.GetOrdinal("FechaRegistro")),
                    RecojoProgramado = reader.GetDateTime(reader.GetOrdinal("RecojoProgramado")),
                    DevolucionLimite = reader.GetDateTime(reader.GetOrdinal("DevolucionLimite")),
                    Estado = reader.GetByte(reader.GetOrdinal("Estado")),
                    EstaVencida = reader.GetBoolean(reader.GetOrdinal("EstaVencida")),
                    DevueltoConAtraso = reader.GetBoolean(reader.GetOrdinal("DevueltoConAtraso")),
                    DevueltoConIncidencia = reader.GetBoolean(reader.GetOrdinal("DevueltoConIncidencia"))
                });
            }

            return new SolicitudesPaginadasDto
            {
                Pagina = pagina,
                RegistrosPorPagina = registrosPorPagina,
                TotalRegistros = totalRegistros,
                TotalPaginas = (int)Math.Ceiling(
                    (double)totalRegistros / registrosPorPagina),
                Datos = lista
            };
        }

        public async Task CancelarSolicitudAsync(int idSolicitud, int idPersona)
        {
            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand("usp_CancelarSolicitud", conexion);

            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add("@IdSolicitud", SqlDbType.Int).Value = idSolicitud;
            comando.Parameters.Add("@IdPersona", SqlDbType.Int).Value = idPersona;

            await conexion.OpenAsync();
            await comando.ExecuteNonQueryAsync();
        }


        public async Task<DetalleSolicitudDto?> ObtenerDetalleSolicitudAsync(
            int idSolicitud, int? idPersona)
        {
            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand("usp_ObtenerDetalleSolicitud", conexion);

            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add("@IdSolicitud", SqlDbType.Int).Value = idSolicitud;
            comando.Parameters.Add("@IdPersona", SqlDbType.Int).Value = (object?)idPersona ?? DBNull.Value;

            await conexion.OpenAsync();

            using var reader = await comando.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
                return null;

            var detalle = new DetalleSolicitudDto
            {
                IdSolicitud = reader.GetInt32(reader.GetOrdinal("IdSolicitud")),
                CodigoSolicitud = reader.GetString(reader.GetOrdinal("CodigoSolicitud")),
                IdSolicitante = reader.GetInt32(reader.GetOrdinal("IdSolicitante")),
                Solicitante = reader.GetString(reader.GetOrdinal("Solicitante")),
                IdModelo = reader.GetInt32(reader.GetOrdinal("IdModelo")),
                Modelo = reader.GetString(reader.GetOrdinal("Modelo")),
                IdEquipoAsignado = reader.IsDBNull(reader.GetOrdinal("IdEquipoAsignado"))
                    ? null : reader.GetInt32(reader.GetOrdinal("IdEquipoAsignado")),
                CodigoInventario = reader.IsDBNull(reader.GetOrdinal("CodigoInventario"))
                    ? null : reader.GetString(reader.GetOrdinal("CodigoInventario")),
                FechaRegistro = reader.GetDateTime(reader.GetOrdinal("FechaRegistro")),
                RecojoProgramado = reader.GetDateTime(reader.GetOrdinal("RecojoProgramado")),
                DevolucionLimite = reader.GetDateTime(reader.GetOrdinal("DevolucionLimite")),
                Estado = reader.GetByte(reader.GetOrdinal("Estado")),
                EstaVencida = reader.GetBoolean(reader.GetOrdinal("EstaVencida")),
                DevueltoConAtraso = reader.GetBoolean(reader.GetOrdinal("DevueltoConAtraso")),
                DevueltoConIncidencia = reader.GetBoolean(reader.GetOrdinal("DevueltoConIncidencia")),
                Motivo = reader.GetString(reader.GetOrdinal("Motivo")),
                LugarRecojo = reader.IsDBNull(reader.GetOrdinal("LugarRecojo"))
                    ? null : reader.GetString(reader.GetOrdinal("LugarRecojo")),
                MotivoCierre = reader.IsDBNull(reader.GetOrdinal("MotivoCierre"))
                    ? null : reader.GetString(reader.GetOrdinal("MotivoCierre")),
                FechaEntregaReal = reader.IsDBNull(reader.GetOrdinal("FechaEntregaReal"))
                    ? null : reader.GetDateTime(reader.GetOrdinal("FechaEntregaReal")),
                CondicionEntrega = reader.IsDBNull(reader.GetOrdinal("CondicionEntrega"))
                    ? null : reader.GetString(reader.GetOrdinal("CondicionEntrega")),
                AccesoriosEntrega = reader.IsDBNull(reader.GetOrdinal("AccesoriosEntrega"))
                    ? null : reader.GetString(reader.GetOrdinal("AccesoriosEntrega")),
                FotoEntregaUrl = reader.IsDBNull(reader.GetOrdinal("FotoEntregaUrl"))
                    ? null : reader.GetString(reader.GetOrdinal("FotoEntregaUrl")),
                FechaDevolucionReal = reader.IsDBNull(reader.GetOrdinal("FechaDevolucionReal"))
                    ? null : reader.GetDateTime(reader.GetOrdinal("FechaDevolucionReal")),
                CondicionDevolucion = reader.IsDBNull(reader.GetOrdinal("CondicionDevolucion"))
                    ? null : reader.GetString(reader.GetOrdinal("CondicionDevolucion")),
                AccesoriosDevolucion = reader.IsDBNull(reader.GetOrdinal("AccesoriosDevolucion"))
                    ? null : reader.GetString(reader.GetOrdinal("AccesoriosDevolucion")),
                MinutosAtraso = reader.GetInt32(reader.GetOrdinal("MinutosAtraso"))
            };

            await reader.NextResultAsync();

            while (await reader.ReadAsync())
            {
                detalle.Incidencias.Add(new IncidenciaSolicitudDto
                {
                    IdIncidencia = reader.GetInt32(reader.GetOrdinal("IdIncidencia")),
                    TipoIncidencia = reader.GetByte(reader.GetOrdinal("TipoIncidencia")),
                    Observacion = reader.IsDBNull(reader.GetOrdinal("Observacion"))
                        ? null : reader.GetString(reader.GetOrdinal("Observacion")),
                    IdSancion = reader.IsDBNull(reader.GetOrdinal("IdSancion"))
                        ? null : reader.GetInt32(reader.GetOrdinal("IdSancion")),
                    TipoSancion = reader.IsDBNull(reader.GetOrdinal("TipoSancion"))
                        ? null : reader.GetByte(reader.GetOrdinal("TipoSancion")),
                    MotivoSancion = reader.IsDBNull(reader.GetOrdinal("MotivoSancion"))
                        ? null : reader.GetString(reader.GetOrdinal("MotivoSancion")),
                    FechaInicio = reader.IsDBNull(reader.GetOrdinal("FechaInicio"))
                        ? null : reader.GetDateTime(reader.GetOrdinal("FechaInicio")),
                    FechaFin = reader.IsDBNull(reader.GetOrdinal("FechaFin"))
                        ? null : reader.GetDateTime(reader.GetOrdinal("FechaFin")),
                    FechaAnulacion = reader.IsDBNull(reader.GetOrdinal("FechaAnulacion"))
                        ? null : reader.GetDateTime(reader.GetOrdinal("FechaAnulacion"))
                });
            }

            return detalle;
        }
    }
}