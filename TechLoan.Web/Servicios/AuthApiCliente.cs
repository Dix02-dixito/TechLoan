using TechLoan.Web.DTOs;

namespace TechLoan.Web.Servicios
{
    public class AuthApiCliente(IHttpClientFactory httpClientFactory)
    {
        private readonly HttpClient _httpClient = httpClientFactory.CreateClient("TechLoanApi");

        //devuelve también el mensaje de error de la Api
        public async Task<(LoginRespuestaDto? Respuesta, string? Mensaje)> LoginAsync(LoginDto modelo)
        {
            try
            {
                var respuesta = await _httpClient.PostAsJsonAsync("api/Auth/login", modelo);
                if (respuesta.IsSuccessStatusCode)
                {
                    var datos = await respuesta.Content.ReadFromJsonAsync<LoginRespuestaDto>();
                    return (datos, null);
                }
                var error = await respuesta.Content.ReadFromJsonAsync<ErrorApiDto>();
                return (null, error?.Mensaje ?? "No fue posible iniciar sesión.");
            }
            catch (HttpRequestException)
            {
                return (null, "No se pudo conectar con el servicio. Inténtalo más tarde.");
            }
        }
    }
}