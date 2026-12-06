using TechLoan.Web.DTOs;

namespace TechLoan.Web.Servicios
{
    public class ApiRespuesta
    {
        // Devuelve éxito o el mensaje de error que mandó la Api
        public static async Task<(bool Exito, string Mensaje)> LeerAsync(HttpResponseMessage respuesta, string mensajeExito)
        {
            if (respuesta.IsSuccessStatusCode)
                return (true, mensajeExito);
            try
            {
                var error = await respuesta.Content.ReadFromJsonAsync<ErrorApiDto>();
                if (!string.IsNullOrWhiteSpace(error?.Mensaje))
                    return (false, error.Mensaje);
            }
            catch (System.Text.Json.JsonException) { }
            return (false, "No fue posible completar la operación.");
        }
    }
}
