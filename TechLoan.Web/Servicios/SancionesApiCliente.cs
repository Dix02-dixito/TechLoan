using TechLoan.Web.DTOs;

namespace TechLoan.Web.Servicios;

public class SancionesApiCliente(IHttpClientFactory httpClientFactory)
{
    private readonly HttpClient _httpClient = httpClientFactory.CreateClient("TechLoanApi");

    public async Task<(bool Exito, string Mensaje, int? IdSancion)> RegistrarSancionAsync(SancionRegistroDto modelo)
    {
        try
        {
            using var respuesta = await _httpClient.PostAsJsonAsync("api/Sanciones", modelo);

            if (!respuesta.IsSuccessStatusCode)
            {
                var error = await ApiRespuesta.LeerAsync(respuesta, "la sancion se registro correctamente");

                return (false, error.Mensaje, null);
            }

            var resultado = await respuesta.Content.ReadFromJsonAsync<SancionRegistroRespuestaDto>();

            if (resultado == null)
            {
                return (false, "no se recibio la respuesta del registro", null);
            }

            return (true, "la sancion se registro correctamente", resultado.IdSancion);
        }
        catch (HttpRequestException)
        {
            return (false, "no se pudo conectar con el servicio de sanciones", null);
        }
        catch (TaskCanceledException)
        {
            return (false, "se agoto el tiempo de espera revise las sanciones antes de reintentar", null);
        }
    }

    public async Task<SancionesPaginadasDto?> ListarSancionesAsync(string? busqueda, byte? estado, int pagina, int registrosPorPagina)
    {
        var parametros = new List<string>
    {
        $"pagina={pagina}",
        $"registrosPorPagina={registrosPorPagina}"
    };

        if (!string.IsNullOrWhiteSpace(busqueda))
        {
            parametros.Add($"busqueda={Uri.EscapeDataString(busqueda)}");
        }

        if (estado.HasValue)
        {
            parametros.Add($"estado={estado.Value}");
        }

        var consulta = string.Join("&", parametros);

        try
        {
            return await _httpClient.GetFromJsonAsync<SancionesPaginadasDto>($"api/Sanciones?{consulta}");
        }
        catch (HttpRequestException)
        {
            return null;
        }
        catch (TaskCanceledException)
        {
            return null;
        }
    }
    public async Task<SancionDetalleDto?> ObtenerSancionAsync(int idSancion)
    {
        try
        {
            using var respuesta = await _httpClient.GetAsync($"api/Sanciones/{idSancion}");

            if (!respuesta.IsSuccessStatusCode)
                return null;

            return await respuesta.Content.ReadFromJsonAsync<SancionDetalleDto>();
        }
        catch (HttpRequestException)
        {
            return null;
        }
        catch (TaskCanceledException)
        {
            return null;
        }
    }

    public async Task<(bool Exito, string Mensaje)> AnularSancionAsync(int idSancion, SancionAnulacionDto modelo)
    {
        try
        {
            using var respuesta = await _httpClient.PutAsJsonAsync($"api/Sanciones/{idSancion}/anular", modelo);

            return await ApiRespuesta.LeerAsync(respuesta, "la sancion fue anulada correctamente");
        }
        catch (HttpRequestException)
        {
            return (false, "no se pudo conectar con el servicio");
        }
        catch (TaskCanceledException)
        {
            return (false, "se agoto el tiempo de espera");
        }
    }

}