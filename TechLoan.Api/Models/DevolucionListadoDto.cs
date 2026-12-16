namespace TechLoan.Api.Models;

public class DevolucionListadoDto
{
    public int IdSolicitud { get; set; }
    public string CodigoSolicitud { get; set; } = string.Empty;
    public string Solicitante { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public string? CodigoInventario { get; set; }
    public DateTime DevolucionLimite { get; set; }
    public bool EstaVencida { get; set; }
    public int MinutosAtraso { get; set; }

    
}
