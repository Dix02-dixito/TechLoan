using TechLoan.Web.DTOs;

namespace TechLoan.Web.Servicios
{
    public class RevisionApiCliente(IHttpClientFactory httpClientFactory)
    {
        private readonly HttpClient _httpClient =
            httpClientFactory.CreateClient("TechLoanApi");

        public async Task<RevisionPaginadaDto?> ListarSolicitudesAsync(
            string? busqueda, byte? estado, int pagina, int registrosPorPagina)
        {
            var parametros = new List<string>
            {
                $"pagina={pagina}",
                $"registrosPorPagina={registrosPorPagina}"
            };

            if (!string.IsNullOrWhiteSpace(busqueda))
                parametros.Add($"busqueda={Uri.EscapeDataString(busqueda)}");

            if (estado.HasValue)
                parametros.Add($"estado={estado.Value}");

            try
            {
                return await _httpClient.GetFromJsonAsync<RevisionPaginadaDto>(
                    $"api/revision-solicitudes?{string.Join("&", parametros)}");
            }
            catch (HttpRequestException)
            {
                return null;
            }
        }

        // Necesita el endpoint GET api/revision-solicitudes/{id}/detalle (ver LEEME, paso 3).
        public async Task<DetalleSolicitudDto?> ObtenerDetalleAsync(int id)
        {
            try
            {
                var respuesta = await _httpClient.GetAsync($"api/revision-solicitudes/{id}/detalle");

                if (!respuesta.IsSuccessStatusCode)
                    return null;

                return await respuesta.Content.ReadFromJsonAsync<DetalleSolicitudDto>();
            }
            catch (HttpRequestException)
            {
                return null;
            }
        }

        public async Task<List<UnidadDisponibleDto>?> ListarUnidadesDisponiblesAsync(int id)
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<List<UnidadDisponibleDto>>(
                    $"api/revision-solicitudes/{id}/unidades-disponibles");
            }
            catch (HttpRequestException)
            {
                return null;
            }
        }

        public async Task<(bool Exito, string Mensaje)> AprobarAsync(int id, int idEquipo, string lugarRecojo)
        {
            try
            {
                using var respuesta = await _httpClient.PostAsJsonAsync(
                    $"api/revision-solicitudes/{id}/aprobar", new { idEquipo, lugarRecojo });

                return await ApiRespuesta.LeerAsync(
                    respuesta, "La solicitud se aprobó y la unidad quedó asignada.");
            }
            catch (HttpRequestException)
            {
                return (false, "No se pudo conectar con el servicio.");
            }
        }

        public async Task<(bool Exito, string Mensaje)> RechazarAsync(int id, string motivo)
        {
            try
            {
                using var respuesta = await _httpClient.PostAsJsonAsync(
                    $"api/revision-solicitudes/{id}/rechazar", new { motivo });

                return await ApiRespuesta.LeerAsync(respuesta, "La solicitud se rechazó.");
            }
            catch (HttpRequestException)
            {
                return (false, "No se pudo conectar con el servicio.");
            }
        }
    }
}
