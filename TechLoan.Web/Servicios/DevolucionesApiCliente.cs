using TechLoan.Web.DTOs;

namespace TechLoan.Web.Servicios;

public class DevolucionesApiCliente(
    IHttpClientFactory httpClientFactory)
{
    private readonly HttpClient _httpClient =
        httpClientFactory.CreateClient("TechLoanApi");

    public async Task<DevolucionesPaginadasDto?>
        ListarDevolucionesPaginadasAsync(
            string? busqueda,
            bool soloVencidos,
            int pagina,
            int registrosPorPagina)
    {
        var parametros = new List<string>
        {
            $"pagina={pagina}",
            $"registrosPorPagina={registrosPorPagina}",
            $"soloVencidos={soloVencidos.ToString().ToLowerInvariant()}"
        };

        if (!string.IsNullOrWhiteSpace(busqueda))
        {parametros.Add( $"busqueda={Uri.EscapeDataString(busqueda)}");
        }

        var consulta = string.Join("&", parametros);

        try
        {
            return await _httpClient .GetFromJsonAsync<DevolucionesPaginadasDto>($"api/Devoluciones/paginadas?{consulta}");
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }

    public async Task<EntregaDetalleDto?> ObtenerEntregaAsync(
        int idSolicitud
        )
    {
        try
        {
            using var respuesta = await _httpClient.GetAsync(
                $"api/Devoluciones/{idSolicitud}");


            if (!respuesta.IsSuccessStatusCode)
            {
                return null;

            }

            return await respuesta.Content.ReadFromJsonAsync<EntregaDetalleDto>();

        }
        catch (HttpRequestException)
        {

            return null;
        }

    }

    public async Task<(bool Exito, string Mensaje, string? FotoUrl)>
    SubirFotoAsync(IFormFile foto)
    {
        try
        {
            using var contenido = new MultipartFormDataContent();

            using var archivo = new StreamContent(
                foto.OpenReadStream());

            contenido.Add(
                archivo,
                "Foto",
                Path.GetFileName(foto.FileName)
            );

            using var respuesta = await _httpClient.PostAsync(
                "api/FotosIncidencias",
                contenido
            );

            if (!respuesta.IsSuccessStatusCode)
            {
                var error = await ApiRespuesta.LeerAsync(
                    respuesta,
                    "Fotografía guardada correctamente"
                );

                return (false, error.Mensaje, null);
            }

            var resultado = await respuesta.Content
                .ReadFromJsonAsync<FotoIncidenciaRespuestaDto>();

            if (resultado == null ||
                string.IsNullOrWhiteSpace(resultado.FotoUrl))
            {
                return (
                    false,
                    "No se recibió la ruta de la fotografía",
                    null
                );
            }

            return (
                true,
                resultado.Mensaje,
                resultado.FotoUrl
            );
        }
        catch (HttpRequestException)
        {
            return (
                false,
                "No se pudo conectar con el servicio de fotografías",
                null
            );
        }
        catch (TaskCanceledException)
        {
            return (
                false,
                "Se agotó el tiempo de espera al subir la fotografía",
                null
            );
        }
    }

    public async Task<(bool Exito, string Mensaje)>
    ConfirmarDevolucionAsync(
        int idSolicitud,
        DevolucionRegistroDto modelo)
    {
        try
        {
            using var respuesta = await _httpClient
                .PostAsJsonAsync(
                    $"api/Devoluciones/{idSolicitud}/confirmar",
                    modelo
                );

            if (!respuesta.IsSuccessStatusCode)
            {
                return await ApiRespuesta.LeerAsync(
                    respuesta,
                    "Devolución registrada correctamente."
                );
            }

            var resultado = await respuesta.Content
                .ReadFromJsonAsync<DevolucionRegistroRespuestaDto>();

            if (resultado == null)
            {
                return (
                    false,
                    "No se recibió el resumen de la devolución."
                );
            }

            return (
                true,
                $"Devolución registrada correctamente. " +
                $"Minutos de atraso: {resultado.MinutosAtraso}. " +
                $"Incidencias registradas: {resultado.IncidenciasRegistradas}."
            );
        }
        catch (HttpRequestException)
        {
            return (
                false,
                "No se pudo conectar con el servicio de devoluciones"
            );
        }
        catch (TaskCanceledException)
        {
            return (
                false,
                "Se agoto el tiempo de espera Comprueba el estado del préstamo antes de volver a intentarlo"
            );
        }
    }
}