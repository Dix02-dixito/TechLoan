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

        public async Task<(bool Exito, string Mensaje)> ValidarRegistroAsync(RegistroValidarDto modelo)
        {
            try
            {
                var respuesta = await _httpClient.PostAsJsonAsync("api/Auth/registro/validar", modelo);
                return await ApiRespuesta.LeerAsync(respuesta, "Te enviamos un código de verificación. Vence en 60 segundos.");
            }
            catch (HttpRequestException)
            {
                return (false, "No se pudo conectar con el servicio.");
            }
        }

        public async Task<(bool Exito, string Mensaje)> ConfirmarRegistroAsync(RegistroConfirmarDto modelo)
        {
            try
            {
                var respuesta = await _httpClient.PostAsJsonAsync("api/Auth/registro/confirmar", modelo);
                return await ApiRespuesta.LeerAsync(respuesta, "Tu cuenta se creó correctamente. Ya puedes iniciar sesión.");
            }
            catch (HttpRequestException)
            {
                return (false, "No se pudo conectar con el servicio.");
            }
        }

        public async Task<(bool Exito, string Mensaje)> SolicitarRecuperacionAsync(RecuperarSolicitarDto modelo)
        {
            try
            {
                var respuesta = await _httpClient.PostAsJsonAsync("api/Auth/recuperar/solicitar", modelo);
                return await ApiRespuesta.LeerAsync(respuesta,
                    "Si el correo está registrado, te enviamos un código de verificación. Vence en 60 segundos.");
            }
            catch (HttpRequestException)
            {
                return (false, "No se pudo conectar con el servicio.");
            }
        }

        public async Task<(bool Exito, string Mensaje)> ConfirmarRecuperacionAsync(RecuperarConfirmarDto modelo)
        {
            try
            {
                var respuesta = await _httpClient.PostAsJsonAsync("api/Auth/recuperar/confirmar", modelo);
                return await ApiRespuesta.LeerAsync(respuesta, "Tu contraseña se actualizó. Ya puedes iniciar sesión.");
            }
            catch (HttpRequestException)
            {
                return (false, "No se pudo conectar con el servicio.");
            }
        }
    }
}