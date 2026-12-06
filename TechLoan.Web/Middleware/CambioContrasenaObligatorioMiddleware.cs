namespace TechLoan.Web.Middleware
{
    public class CambioContrasenaObligatorioMiddleware(RequestDelegate siguiente)
    {
        public async Task InvokeAsync(HttpContext contexto)
        {
            var debeCambiar = contexto.User.Identity?.IsAuthenticated == true
                              && contexto.User.FindFirst("DebeCambiarContrasena")?.Value == "True";
            var ruta = contexto.Request.Path;
            var permitida = ruta.StartsWithSegments("/Cuenta/MiCuenta", StringComparison.OrdinalIgnoreCase)
                            || ruta.StartsWithSegments("/Cuenta/CerrarSesion", StringComparison.OrdinalIgnoreCase);
            if (debeCambiar && !permitida)
            {
                contexto.Response.Redirect("/Cuenta/MiCuenta");
                return;
            }
            await siguiente(contexto);
        }
    }
}
