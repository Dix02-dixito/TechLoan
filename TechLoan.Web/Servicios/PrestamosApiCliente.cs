using System.Net.Http.Json;
using TechLoan.Web.DTOs;

namespace TechLoan.Web.Servicios
{
    public class PrestamosApiCliente(IHttpClientFactory httpClientFactory)
    {
        private readonly IHttpClientFactory _httpClientFactory = httpClientFactory;

        public async Task<List<PrestamoListadoDto>> ListarMisPrestamosAsync()
        {
            var cliente = _httpClientFactory.CreateClient("TechLoanApi");

            var resultado = await cliente.GetFromJsonAsync<List<PrestamoListadoDto>>(
                "api/Prestamos/mis-prestamos");

            return resultado ?? [];
        }
    }
}
