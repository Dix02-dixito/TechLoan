using System.Net.Http.Json;
using TechLoan.Web.DTOs;

namespace TechLoan.Web.Servicios
{
    public class DashboardApiCliente(IHttpClientFactory httpClientFactory)
    {
        private readonly HttpClient _httpClient =
            httpClientFactory.CreateClient("TechLoanApi");

        public async Task<DashboardUsuarioDto?> ObtenerDashboardAsync()
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<DashboardUsuarioDto>(
                    "api/Dashboard/usuario");
            }
            catch (HttpRequestException)
            {
                return null;
            }
        }
    }
}