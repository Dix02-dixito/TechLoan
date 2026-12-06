using TechLoan.Web.DTOs;

namespace TechLoan.Web.Servicios
{
    public class UsuariosApiCliente(IHttpClientFactory httpClientFactory)
    {
        private readonly HttpClient _httpClient = httpClientFactory.CreateClient("TechLoanApi");

        public async Task<UsuariosPaginadosDto?> ListarUsuariosPaginadosAsync(string? busqueda, int? tipoPersona,
                                                                              bool? activo, int pagina, int registrosPorPagina)
        {
            var parametros = new List<string> { $"pagina={pagina}", $"registrosPorPagina={registrosPorPagina}" };
            if (!string.IsNullOrWhiteSpace(busqueda))
                parametros.Add($"busqueda={Uri.EscapeDataString(busqueda)}");
            if (tipoPersona.HasValue)
                parametros.Add($"tipoPersona={tipoPersona.Value}");
            if (activo.HasValue)
                parametros.Add($"activo={activo.Value.ToString().ToLower()}");
            var consulta = string.Join("&", parametros);
            try
            {
                return await _httpClient.GetFromJsonAsync<UsuariosPaginadosDto>($"api/Usuarios?{consulta}");
            }
            catch (HttpRequestException)
            {
                return null;
            }
        }

        public async Task<(bool Exito, string Mensaje)> RegistrarPersonaPadronAsync(UsuarioRegistroDto modelo)
        {
            try
            {
                var respuesta = await _httpClient.PostAsJsonAsync("api/Usuarios/padron", modelo);
                return await ApiRespuesta.LeerAsync(respuesta, "La persona se registró en el padrón correctamente.");
            }
            catch (HttpRequestException)
            {
                return (false, "No se pudo conectar con el servicio.");
            }
        }

        public async Task<(bool Exito, string Mensaje)> CrearEncargadoAsync(EncargadoRegistroDto modelo)
        {
            try
            {
                var respuesta = await _httpClient.PostAsJsonAsync("api/Usuarios/encargados", modelo);
                return await ApiRespuesta.LeerAsync(respuesta,
                    "El encargado se creó correctamente. Deberá cambiar su contraseña al ingresar.");
            }
            catch (HttpRequestException)
            {
                return (false, "No se pudo conectar con el servicio.");
            }
        }
    }
}
