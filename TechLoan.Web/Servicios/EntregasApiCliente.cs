using TechLoan.Web.DTOs;
using TechLoan.Web.ViewModels;

namespace TechLoan.Web.Servicios
{
    public class EntregasApiCliente(IHttpClientFactory httpClientFactory)
    {
        private readonly HttpClient _httpClient =
            httpClientFactory.CreateClient("TechLoanApi");

        public async Task<EntregasPaginadasDto?> ListarPendientesAsync(
            string? busqueda, int pagina, int registrosPorPagina)
        {
            var parametros = new List<string>
            {
                $"pagina={pagina}",
                $"registrosPorPagina={registrosPorPagina}"
            };

            if (!string.IsNullOrWhiteSpace(busqueda))
                parametros.Add($"busqueda={Uri.EscapeDataString(busqueda)}");

            try
            {
                return await _httpClient.GetFromJsonAsync<EntregasPaginadasDto>(
                    $"api/Entregas?{string.Join("&", parametros)}");
            }
            catch (HttpRequestException)
            {
                return null;
            }
        }

        public async Task<(bool Exito, string Mensaje)> ConfirmarEntregaAsync(
            int id, EntregaFormViewModel modelo)
        {
            try
            {
                using var respuesta = await _httpClient.PostAsJsonAsync(
                    $"api/Entregas/{id}/confirmar", new
                    {
                        condicionEntrega = modelo.CondicionEntrega,
                        accesoriosEntrega = modelo.AccesoriosEntrega,
                        fotoEntregaUrl = modelo.FotoEntregaUrl
                    });

                return await ApiRespuesta.LeerAsync(
                    respuesta, "La entrega se registró. El préstamo quedó activo.");
            }
            catch (HttpRequestException)
            {
                return (false, "No se pudo conectar con el servicio.");
            }
        }

        public async Task<(bool Exito, string Mensaje)> AnularReservaAsync(int id, string motivo)
        {
            try
            {
                using var respuesta = await _httpClient.PostAsJsonAsync(
                    $"api/Entregas/{id}/anular", new { motivo });

                return await ApiRespuesta.LeerAsync(
                    respuesta, "La reserva se anuló y la unidad quedó liberada.");
            }
            catch (HttpRequestException)
            {
                return (false, "No se pudo conectar con el servicio.");
            }
        }
    }
}
