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

        public async Task<UsuarioDetalleDto?> ObtenerUsuarioAsync(int id)
        {
            try
            {
                var respuesta = await _httpClient.GetAsync($"api/Usuarios/{id}");
                if (!respuesta.IsSuccessStatusCode)
                    return null;
                return await respuesta.Content.ReadFromJsonAsync<UsuarioDetalleDto>();
            }
            catch (HttpRequestException)
            {
                return null;
            }
        }

        public async Task<(bool Exito, string Mensaje)> ActualizarUsuarioAsync(int id, UsuarioActualizacionDto modelo)
        {
            try
            {
                var respuesta = await _httpClient.PutAsJsonAsync($"api/Usuarios/{id}", modelo);
                return await ApiRespuesta.LeerAsync(respuesta, "Los datos del usuario se actualizaron correctamente.");
            }
            catch (HttpRequestException)
            {
                return (false, "No se pudo conectar con el servicio.");
            }
        }

        public async Task<(bool Exito, string Mensaje)> CambiarEstadoUsuarioAsync(int id, bool activo)
        {
            try
            {
                var respuesta = await _httpClient.PutAsJsonAsync($"api/Usuarios/{id}/estado",
                                                                 new CambioEstadoDto { Activo = activo });
                return await ApiRespuesta.LeerAsync(respuesta, activo ? "El usuario fue activado." : "El usuario fue desactivado.");
            }
            catch (HttpRequestException)
            {
                return (false, "No se pudo conectar con el servicio.");
            }
        }
    }
}
