namespace TechLoan.Api.Servicios
{
    public class CorreoServicio(ILogger<CorreoServicio> logger) : ICorreoServicio
    {
        public Task EnviarCodigoAsync(string destino, string codigo)
        {
            logger.LogWarning("CÓDIGO DE VERIFICACIÓN para {Destino}: {Codigo}", destino, codigo);
            return Task.CompletedTask;
        }
    }
}

// Versión de desarrollo: muestra el código en la consola de la Api.
// El envío real por SMTP se agrega en la Fase 5