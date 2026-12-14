using System.Globalization;
using TechLoan.Web.DTOs;

namespace TechLoan.Web.Servicios
{
    public class CatalogoApiCliente(IHttpClientFactory httpClientFactory)
    {
        private readonly HttpClient _httpClient =
            httpClientFactory.CreateClient("TechLoanApi");

        public async Task<CatalogoPaginadoDto?> ListarCatalogoAsync(
            string? busqueda,
            int? idCategoria,
            DateTime? recojo,
            DateTime? limite,
            int pagina,
            int registrosPorPagina)
        {
            var parametros = new List<string>
            {
                $"pagina={pagina}",
                $"registrosPorPagina={registrosPorPagina}"
            };

            if (!string.IsNullOrWhiteSpace(busqueda))
                parametros.Add($"busqueda={Uri.EscapeDataString(busqueda)}");

            if (idCategoria.HasValue)
                parametros.Add($"idCategoria={idCategoria.Value}");

            if (recojo.HasValue && limite.HasValue)
            {
                parametros.Add($"recojo={Uri.EscapeDataString(
                    recojo.Value.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture))}");

                parametros.Add($"limite={Uri.EscapeDataString(
                    limite.Value.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture))}");
            }

            var consulta = string.Join("&", parametros);

            try
            {
                return await _httpClient.GetFromJsonAsync<CatalogoPaginadoDto>(
                    $"api/Catalogo?{consulta}");
            }
            catch (HttpRequestException)
            {
                return null;
            }
        }

        public async Task<int?> ConsultarDisponibilidadAsync(
            int idModelo, DateTime recojo, DateTime limite)
        {
            var consulta =
                $"recojo={Uri.EscapeDataString(recojo.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture))}" +
                $"&limite={Uri.EscapeDataString(limite.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture))}";

            try
            {
                var respuesta = await _httpClient.GetFromJsonAsync<DisponibilidadDto>(
                    $"api/Catalogo/{idModelo}/disponibilidad?{consulta}");

                return respuesta?.UnidadesDisponibles;
            }
            catch (HttpRequestException)
            {
                return null;
            }
        }


        public async Task<ModeloEquipoDto?> ObtenerDetalleAsync(int idModelo)
        {
            try
            {
                var respuesta = await _httpClient.GetAsync(
                    $"api/Catalogo/{idModelo}");

                if (!respuesta.IsSuccessStatusCode)
                    return null;

                return await respuesta.Content.ReadFromJsonAsync<ModeloEquipoDto>();
            }
            catch (HttpRequestException)
            {
                return null;
            }
        }
        

    }

    public class DisponibilidadDto
    {
        public int IdModelo { get; set; }
        public int UnidadesDisponibles { get; set; }
        public bool Disponible { get; set; }
    }


}