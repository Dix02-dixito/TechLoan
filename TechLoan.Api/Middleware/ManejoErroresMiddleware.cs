using Microsoft.Data.SqlClient;

namespace TechLoan.Api.Middleware
{
    public class ManejoErroresMiddleware(RequestDelegate siguiente)
    {
        public async Task InvokeAsync(HttpContext contexto)
        {
            try
            {
                await siguiente(contexto);
            }
            catch (SqlException ex) when (ex.Number >= 50000 && ex.Number <= 50999)
            {
                contexto.Response.StatusCode = StatusCodes.Status400BadRequest;
                await contexto.Response.WriteAsJsonAsync(new { mensaje = ex.Message });
            }
        }
    }
}
