namespace TechLoan.Web.DTOs;

public class EntregaDetalleDto
{
    public int IdPrestamo { get; set; }

    public string CodigoInventario { get; set; } = string.Empty;

    public DateTime FechaEntregaReal { get; set; }

    public string CondicionEntrega { get; set; } = string.Empty;

    public string? AccesoriosEntrega { get; set; }

    public string? FotoEntregaUrl { get; set; }

    public DateTime DevolucionLimite { get; set; }

    public int MinutosAtraso { get; set; }
}