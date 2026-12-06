using TechLoan.Web.DTOs;

namespace TechLoan.Web.Servicios
{
    public class CuentaApiCliente(IHttpClientFactory httpClientFactory)
    {
        private readonly HttpClient _httpClient = httpClientFactory.CreateClient("TechLoanApi");

        public async Task<UsuarioDetalleDto?> ObtenerPerfilAsync()
        {
            try
            {
                var respuesta = await _httpClient.GetAsync("api/Cuenta/perfil");
                if (!respuesta.IsSuccessStatusCode)
                    return null;
                return await respuesta.Content.ReadFromJsonAsync<UsuarioDetalleDto>();
            }
            catch (HttpRequestException)
            {
                return null;
            }
        }

        public async Task<(bool Exito, string Mensaje)> CambiarContrasenaAsync(CambiarContrasenaDto modelo)
        {
            try
            {
                var respuesta = await _httpClient.PutAsJsonAsync("api/Cuenta/contrasena", modelo);
                return await ApiRespuesta.LeerAsync(respuesta, "Tu contraseña se actualizó correctamente.");
            }
            catch (HttpRequestException)
            {
                return (false, "No se pudo conectar con el servicio.");
            }
        }
    }
}
