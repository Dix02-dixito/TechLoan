using TechLoan.Web.DTOs;

namespace TechLoan.Web.Servicios
{
    public class DashboardGestionApiCliente(IHttpClientFactory httpClientFactory)
    {
        private readonly HttpClient _httpClient =
            httpClientFactory.CreateClient("TechLoanApi");

        public async Task<DashboardEncargadoDto?> ObtenerEncargadoAsync()
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<DashboardEncargadoDto>(
                    "api/dashboard-gestion/encargado");
            }
            catch (HttpRequestException)
            {
                return null;
            }
        }

        public async Task<DashboardAdministradorDto?> ObtenerAdministradorAsync()
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<DashboardAdministradorDto>(
                    "api/dashboard-gestion/administrador");
            }
            catch (HttpRequestException)
            {
                return null;
            }
        }
    }
}
