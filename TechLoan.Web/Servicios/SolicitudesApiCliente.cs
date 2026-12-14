
using System.Net.Http.Json;
using System.Globalization;
using TechLoan.Web.DTOs;

namespace TechLoan.Web.Servicios
{
    public class SolicitudesApiCliente(IHttpClientFactory httpClientFactory)
    {
        private readonly HttpClient _httpClient =
            httpClientFactory.CreateClient("TechLoanApi");

        public async Task<HttpResponseMessage> RegistrarSolicitudAsync(
            RegistrarSolicitudDto modelo)
        {
            return await _httpClient.PostAsJsonAsync(
                "api/Solicitudes", modelo);
        }

        public async Task<SolicitudesPaginadasDto?> ListarMisSolicitudesAsync(
            string? busqueda,
            byte? estado,
            DateTime? desde,
            DateTime? hasta,
            int pagina,
            int registrosPorPagina)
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

            if (desde.HasValue)
                parametros.Add($"desde={Uri.EscapeDataString(
                    desde.Value.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture))}");

            if (hasta.HasValue)
                parametros.Add($"hasta={Uri.EscapeDataString(
                    hasta.Value.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture))}");

            var consulta = string.Join("&", parametros);

            return await _httpClient.GetFromJsonAsync<SolicitudesPaginadasDto>(
                $"api/Solicitudes/mis-solicitudes?{consulta}");
        }

        public async Task<HttpResponseMessage> CancelarSolicitudAsync(int id)
        {
            return await _httpClient.PutAsync(
                $"api/Solicitudes/{id}/cancelar", null);
        }

        public async Task<DetalleSolicitudDto?> ObtenerDetalleSolicitudAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<DetalleSolicitudDto>(
                $"api/Solicitudes/{id}/detalle");
        }
    }
}
