using TechLoan.Web.DTOs;

namespace TechLoan.Web.Servicios;

public class IncidenciasApiCliente(
    IHttpClientFactory httpClientFactory)
{
    private readonly HttpClient _httpClient =
        httpClientFactory.CreateClient("TechLoanApi");

    public async Task<IncidenciasPaginadasDto?>
        ListarIncidenciasPaginadasAsync(
            string? busqueda,
            byte? estado,
            int pagina,
            int registrosPorPagina)
    {
        var parametros = new List<string>
        {
            $"pagina={pagina}",
            $"registrosPorPagina={registrosPorPagina}"
        };

        if (!string.IsNullOrWhiteSpace(busqueda))
        {
            parametros.Add(
                $"busqueda={Uri.EscapeDataString(busqueda)}"
            );
        }

        if (estado.HasValue)
        {
            parametros.Add($"estado={estado.Value}");
        }

        var consulta = string.Join("&", parametros);

        try
        {
            return await _httpClient.GetFromJsonAsync<IncidenciasPaginadasDto>( $"api/Incidencias/paginadas?{consulta}");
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

    public async Task<IncidenciaDetalleDto?> ObtenerIncidenciaAsync(int idIncidencia)
    {
        try
        {
            using var respuesta = await _httpClient.GetAsync($"api/Incidencias/{idIncidencia}");

            if (!respuesta.IsSuccessStatusCode)
                return null;

            return await respuesta.Content.ReadFromJsonAsync<IncidenciaDetalleDto>();
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }

    public async Task<(bool Exito, string Mensaje)> MarcarIncidenciaRevisadaAsync(int idIncidencia)
    {
        try
        {
            using var respuesta = await _httpClient.PutAsync($"api/Incidencias/{idIncidencia}/revisar", null);

            return await ApiRespuesta.LeerAsync(respuesta, "la incidencia fue revisada correctamente");
        }
        catch (HttpRequestException)
        {
            return (false, "no se pudo conectar con el servicio");
        }
    }

    public async Task<(byte[] Datos, string TipoContenido)?> ObtenerFotoAsync(string nombreArchivo)
    {
        try
        {
            using var respuesta = await _httpClient.GetAsync($"api/FotosIncidencias/{Uri.EscapeDataString(nombreArchivo)}");

            if (!respuesta.IsSuccessStatusCode)
                return null;

            var tipoContenido = respuesta.Content.Headers.ContentType?.MediaType;

            if (tipoContenido != "image/png" && tipoContenido != "image/jpeg")
                return null;

            var datos = await respuesta.Content.ReadAsByteArrayAsync();

            return (datos, tipoContenido);
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }

}