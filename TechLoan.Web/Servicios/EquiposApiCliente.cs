using TechLoan.Web.DTOs;
using TechLoan.Web.ViewModels;

namespace TechLoan.Web.Servicios
{
    public class EquiposApiCliente(IHttpClientFactory httpClientFactory)
    {
        private readonly HttpClient _httpClient =
            httpClientFactory.CreateClient("TechLoanApi");

        public async Task<EquiposPaginadosDto?> ListarEquiposAsync(
            string? busqueda, int? idCategoria, string? estadoActual,
            int pagina, int registrosPorPagina)
        {
            var parametros = new List<string>
            {
                $"pagina={pagina}",
                $"registrosPorPagina={registrosPorPagina}"
            };

            if (!string.IsNullOrWhiteSpace(busqueda))
                parametros.Add($"busqueda={Uri.EscapeDataString(busqueda)}");

            if (idCategoria.HasValue)
                parametros.Add($"idCategoria={idCategoria.Value}");

            if (!string.IsNullOrWhiteSpace(estadoActual))
                parametros.Add($"estadoActual={Uri.EscapeDataString(estadoActual)}");

            try
            {
                return await _httpClient.GetFromJsonAsync<EquiposPaginadosDto>(
                    $"api/Equipos?{string.Join("&", parametros)}");
            }
            catch (HttpRequestException)
            {
                return null;
            }
        }

        public async Task<EquipoDetalleDto?> ObtenerEquipoAsync(int id)
        {
            try
            {
                var respuesta = await _httpClient.GetAsync($"api/Equipos/{id}");

                if (!respuesta.IsSuccessStatusCode)
                    return null;

                return await respuesta.Content.ReadFromJsonAsync<EquipoDetalleDto>();
            }
            catch (HttpRequestException)
            {
                return null;
            }
        }

        public async Task<(bool Exito, string Mensaje)> RegistrarEquipoAsync(EquipoFormViewModel modelo)
        {
            try
            {
                using var respuesta = await _httpClient.PostAsJsonAsync("api/Equipos", new
                {
                    idModelo = modelo.IdModelo,
                    codigoInventario = modelo.CodigoInventario,
                    ubicacion = modelo.Ubicacion
                });

                return await ApiRespuesta.LeerAsync(respuesta, "La unidad se registró correctamente.");
            }
            catch (HttpRequestException)
            {
                return (false, "No se pudo conectar con el servicio.");
            }
        }

        public async Task<(bool Exito, string Mensaje)> ActualizarEquipoAsync(
            int id, EquipoFormViewModel modelo)
        {
            try
            {
                // codigoInventario se envía por si la Api lo admite (ver LEEME, mejora opcional).
                using var respuesta = await _httpClient.PutAsJsonAsync($"api/Equipos/{id}", new
                {
                    idModelo = modelo.IdModelo,
                    ubicacion = modelo.Ubicacion,
                    codigoInventario = modelo.CodigoInventario
                });

                return await ApiRespuesta.LeerAsync(respuesta, "La unidad se actualizó correctamente.");
            }
            catch (HttpRequestException)
            {
                return (false, "No se pudo conectar con el servicio.");
            }
        }

        // 1 = Operativo, 2 = En mantenimiento, 3 = Dado de baja
        public async Task<(bool Exito, string Mensaje)> CambiarEstadoTecnicoAsync(int id, byte estadoTecnico)
        {
            try
            {
                using var respuesta = await _httpClient.PutAsJsonAsync(
                    $"api/Equipos/{id}/estado-tecnico", new { estadoTecnico });

                var mensajeExito = estadoTecnico switch
                {
                    1 => "La unidad volvió a estar operativa.",
                    2 => "La unidad se envió a mantenimiento.",
                    _ => "La unidad se dio de baja."
                };

                return await ApiRespuesta.LeerAsync(respuesta, mensajeExito);
            }
            catch (HttpRequestException)
            {
                return (false, "No se pudo conectar con el servicio.");
            }
        }
    }
}
