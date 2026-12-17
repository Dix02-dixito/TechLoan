using TechLoan.Web.DTOs;

namespace TechLoan.Web.Servicios
{
    public class ModelosApiCliente(IHttpClientFactory httpClientFactory)
    {
        private readonly HttpClient _httpClient =
            httpClientFactory.CreateClient("TechLoanApi");

        public async Task<ModelosPaginadosDto?> ListarModelosAsync(
            string? busqueda,
            int? idCategoria,
            bool soloActivos,
            int pagina,
            int registrosPorPagina)
        {
            var parametros = new List<string>
            {
                $"pagina={pagina}",
                $"registrosPorPagina={registrosPorPagina}",
                $"soloActivos={soloActivos.ToString().ToLower()}"
            };

            if (!string.IsNullOrWhiteSpace(busqueda))
                parametros.Add($"busqueda={Uri.EscapeDataString(busqueda)}");

            if (idCategoria.HasValue)
                parametros.Add($"idCategoria={idCategoria.Value}");

            var consulta = string.Join("&", parametros);

            try
            {
                return await _httpClient.GetFromJsonAsync<ModelosPaginadosDto>(
                    $"api/Modelos?{consulta}");
            }
            catch (HttpRequestException)
            {
                return null;
            }
        }

        public async Task<ModeloEquipoDto?> ObtenerModeloAsync(int id)
        {
            try
            {
                var respuesta = await _httpClient.GetAsync($"api/Modelos/{id}");

                if (!respuesta.IsSuccessStatusCode)
                    return null;

                return await respuesta.Content.ReadFromJsonAsync<ModeloEquipoDto>();
            }
            catch (HttpRequestException)
            {
                return null;
            }
        }

        public async Task<(bool Exito, string Mensaje)> RegistrarModeloAsync(
            ModeloEquipoDto modelo)
        {
            try
            {
                using var respuesta = await _httpClient.PostAsJsonAsync(
                    "api/Modelos", modelo);

                return await ApiRespuesta.LeerAsync(
                    respuesta,
                    "El modelo se registró correctamente.");
            }
            catch (HttpRequestException)
            {
                return (false, "No se pudo conectar con el servicio.");
            }
        }

        public async Task<(bool Exito, string Mensaje)> ActualizarModeloAsync(
            int id,
            ModeloEquipoDto modelo)
        {
            try
            {
                using var respuesta = await _httpClient.PutAsJsonAsync(
                    $"api/Modelos/{id}", modelo);

                return await ApiRespuesta.LeerAsync(
                    respuesta,
                    "El modelo se actualizó correctamente.");
            }
            catch (HttpRequestException)
            {
                return (false, "No se pudo conectar con el servicio.");
            }
        }

        public async Task<(bool Exito, string Mensaje)> CambiarEstadoModeloAsync(
            int id,
            bool activo)
        {
            try
            {
                using var respuesta = await _httpClient.PutAsJsonAsync(
                    $"api/Modelos/{id}/estado",
                    new ModeloEquipoDto { Activo = activo });

                return await ApiRespuesta.LeerAsync(
                    respuesta,
                    activo
                        ? "El modelo fue activado correctamente."
                        : "El modelo fue desactivado correctamente.");
            }
            catch (HttpRequestException)
            {
                return (false, "No se pudo conectar con el servicio.");
            }
        }

        public async Task<List<CategoriaDto>?> ListarCategoriasAsync()
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<List<CategoriaDto>>(
                    "api/Categorias?soloActivas=true");
            }
            catch (HttpRequestException)
            {
                return null;
            }
        }
    }
}
