using Microsoft.Data.SqlClient;
using System.Data;
using TechLoan.Api.Datos.Interfaces;
using TechLoan.Api.Models;

namespace TechLoan.Api.Datos.Implementaciones
{
    public class ModeloDatos(IConfiguration configuration) : IModeloDatos
    {
        private readonly string _cadenaConexion =
            configuration.GetConnectionString("TechLoan")!;

        public async Task<ModelosPaginadosDto> ListarModelosAsync(
            string? busqueda, int? idCategoria, bool soloActivos,
            int pagina, int registrosPorPagina)
        {
            var lista = new List<ModeloEquipoDto>();
            int totalRegistros = 0;

            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand("usp_ListarModelos", conexion);

            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add("@Busqueda", SqlDbType.NVarChar, 100).Value =
                (object?)busqueda ?? DBNull.Value;
            comando.Parameters.Add("@IdCategoria", SqlDbType.Int).Value =
                (object?)idCategoria ?? DBNull.Value;
            comando.Parameters.Add("@SoloActivos", SqlDbType.Bit).Value = soloActivos;
            comando.Parameters.Add("@Pagina", SqlDbType.Int).Value = pagina;
            comando.Parameters.Add("@RegistrosPorPagina", SqlDbType.Int).Value = registrosPorPagina;

            await conexion.OpenAsync();

            using var reader = await comando.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                totalRegistros = reader.GetInt32(reader.GetOrdinal("TotalRegistros"));

                lista.Add(new ModeloEquipoDto
                {
                    IdModelo = reader.GetInt32(reader.GetOrdinal("IdModelo")),
                    IdCategoria = reader.GetInt32(reader.GetOrdinal("IdCategoria")),
                    Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
                    Marca = reader.GetString(reader.GetOrdinal("Marca")),
                    FotoUrl = reader.IsDBNull(reader.GetOrdinal("FotoUrl"))
                        ? null : reader.GetString(reader.GetOrdinal("FotoUrl")),
                    Accesorios = reader.IsDBNull(reader.GetOrdinal("Accesorios"))
                        ? null : reader.GetString(reader.GetOrdinal("Accesorios")),
                    Categoria = reader.GetString(reader.GetOrdinal("Categoria")),
                    Activo = reader.GetBoolean(reader.GetOrdinal("Activo")),
                    Unidades = reader.GetInt32(reader.GetOrdinal("Unidades"))
                });
            }

            return new ModelosPaginadosDto
            {
                Pagina = pagina,
                RegistrosPorPagina = registrosPorPagina,
                TotalRegistros = totalRegistros,
                TotalPaginas = (int)Math.Ceiling((double)totalRegistros / registrosPorPagina),
                Datos = lista
            };
        }

        public async Task<ModeloEquipoDto?> ObtenerModeloAsync(int id)
        {
            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand("""
                EXEC usp_ObtenerModelo @IdModelo;
                SELECT COUNT(*) FROM Equipo WHERE IdModelo = @IdModelo AND EstadoTecnico <> 3;
                """, conexion);

            comando.Parameters.Add("@IdModelo", SqlDbType.Int).Value = id;

            await conexion.OpenAsync();

            using var reader = await comando.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                var modelo = new ModeloEquipoDto
                {
                    IdModelo = reader.GetInt32(reader.GetOrdinal("IdModelo")),
                    IdCategoria = reader.GetInt32(reader.GetOrdinal("IdCategoria")),
                    Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
                    Marca = reader.GetString(reader.GetOrdinal("Marca")),
                    FotoUrl = reader.IsDBNull(reader.GetOrdinal("FotoUrl"))
                        ? null : reader.GetString(reader.GetOrdinal("FotoUrl")),
                    Accesorios = reader.IsDBNull(reader.GetOrdinal("Accesorios"))
                        ? null : reader.GetString(reader.GetOrdinal("Accesorios")),
                    Categoria = reader.GetString(reader.GetOrdinal("Categoria")),
                    Activo = reader.GetBoolean(reader.GetOrdinal("Activo"))
                };

                await reader.NextResultAsync();
                await reader.ReadAsync();
                modelo.Unidades = modelo.UnidadesOriginales = reader.GetInt32(0);
                return modelo;
            }

            return null;
        }

        public async Task<int> RegistrarModeloAsync(ModeloEquipoDto modelo)
        {
            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand("usp_RegistrarModelo", conexion);

            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add("@IdCategoria", SqlDbType.Int).Value = modelo.IdCategoria;
            comando.Parameters.Add("@Nombre", SqlDbType.NVarChar, 100).Value = modelo.Nombre;
            comando.Parameters.Add("@Marca", SqlDbType.NVarChar, 50).Value = modelo.Marca;
            comando.Parameters.Add("@FotoUrl", SqlDbType.NVarChar, 300).Value =
                (object?)modelo.FotoUrl ?? DBNull.Value;
            comando.Parameters.Add("@Accesorios", SqlDbType.NVarChar, 300).Value =
                (object?)modelo.Accesorios ?? DBNull.Value;

            await conexion.OpenAsync();

            using var transaccion = (SqlTransaction)await conexion.BeginTransactionAsync();
            comando.Transaction = transaccion;
            int id = Convert.ToInt32(await comando.ExecuteScalarAsync());
            await AjustarUnidadesAsync(conexion, transaccion, id, modelo.Unidades, 0);
            await transaccion.CommitAsync();
            return id;
        }

        public async Task ActualizarModeloAsync(int id, ModeloEquipoDto modelo)
        {
            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand("usp_ActualizarModelo", conexion);

            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add("@IdModelo", SqlDbType.Int).Value = id;
            comando.Parameters.Add("@IdCategoria", SqlDbType.Int).Value = modelo.IdCategoria;
            comando.Parameters.Add("@Nombre", SqlDbType.NVarChar, 100).Value = modelo.Nombre;
            comando.Parameters.Add("@Marca", SqlDbType.NVarChar, 50).Value = modelo.Marca;
            comando.Parameters.Add("@FotoUrl", SqlDbType.NVarChar, 300).Value =
                (object?)modelo.FotoUrl ?? DBNull.Value;
            comando.Parameters.Add("@Accesorios", SqlDbType.NVarChar, 300).Value =
                (object?)modelo.Accesorios ?? DBNull.Value;

            await conexion.OpenAsync();
            using var transaccion = (SqlTransaction)await conexion.BeginTransactionAsync();
            comando.Transaction = transaccion;
            await comando.ExecuteNonQueryAsync();
            await AjustarUnidadesAsync(conexion, transaccion, id, modelo.Unidades, modelo.UnidadesOriginales);
            await transaccion.CommitAsync();
        }

        private static async Task AjustarUnidadesAsync(SqlConnection conexion, SqlTransaction transaccion,
            int id, int? unidades, int? originales)
        {
            // Los clientes que omiten el campo conservan el inventario existente.
            if (unidades is null) return;

            const string sql = """
                DECLARE @Actual int = (
                    SELECT COUNT(*) FROM Equipo WITH (UPDLOCK, HOLDLOCK)
                    WHERE IdModelo = @IdModelo AND EstadoTecnico <> 3
                );
                IF @Originales IS NOT NULL AND @Originales <> @Actual
                    THROW 50207, N'El inventario cambió. Vuelve a abrir el modelo antes de guardar.', 1;

                DECLARE @Diferencia int = @Unidades - @Actual;
                IF @Diferencia > 0
                BEGIN
                    IF NOT EXISTS (SELECT 1 FROM ModeloEquipo WHERE IdModelo = @IdModelo AND Activo = 1)
                        THROW 50301, N'Activa el modelo antes de añadir unidades.', 1;
                    IF @Diferencia > 1000
                        THROW 50208, N'Puedes añadir hasta 1000 unidades por operación.', 1;

                    ;WITH Numeros AS (
                        SELECT 1 AS n
                        UNION ALL SELECT n + 1 FROM Numeros WHERE n < @Diferencia
                    )
                    INSERT INTO Equipo (IdModelo, CodigoInventario, Ubicacion)
                    SELECT @IdModelo, CONCAT('TL-', LEFT(REPLACE(CONVERT(varchar(36), NEWID()), '-', ''), 17)),
                           N'Por asignar'
                    FROM Numeros OPTION (MAXRECURSION 1000);
                END
                ELSE IF @Diferencia < 0
                BEGIN
                    DECLARE @Bajas int = -@Diferencia;
                    ;WITH Candidatas AS (
                        SELECT TOP (@Bajas) e.EstadoTecnico
                        FROM Equipo e
                        WHERE e.IdModelo = @IdModelo AND e.EstadoTecnico = 1
                          AND NOT EXISTS (
                              SELECT 1 FROM Solicitud s WITH (HOLDLOCK)
                              WHERE s.IdEquipoAsignado = e.IdEquipo AND s.Estado IN (2, 3)
                          )
                        ORDER BY e.IdEquipo DESC
                    )
                    UPDATE Candidatas SET EstadoTecnico = 3;
                    IF @@ROWCOUNT <> @Bajas
                        THROW 50209, N'No hay suficientes unidades libres. Revisa las reservas, préstamos y equipos en mantenimiento.', 1;
                END
                """;

            using var ajuste = new SqlCommand(sql, conexion, transaccion);
            ajuste.Parameters.Add("@IdModelo", SqlDbType.Int).Value = id;
            ajuste.Parameters.Add("@Unidades", SqlDbType.Int).Value = unidades.Value;
            ajuste.Parameters.Add("@Originales", SqlDbType.Int).Value = (object?)originales ?? DBNull.Value;
            await ajuste.ExecuteNonQueryAsync();
        }

        public async Task CambiarEstadoModeloAsync(int id, bool activo)
        {
            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand("usp_CambiarEstadoModelo", conexion);

            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add("@IdModelo", SqlDbType.Int).Value = id;
            comando.Parameters.Add("@Activo", SqlDbType.Bit).Value = activo;

            await conexion.OpenAsync();
            await comando.ExecuteNonQueryAsync();
        }
    }
}