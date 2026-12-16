namespace TechLoan.Api.Models;

public class IncidenciaDetalleDto
{
    public int IdIncidencia { get; set; }

    public byte Tipo { get; set; }

    public DateTime FechaRegistro { get; set; }

    public string? Observacion { get; set; }

    public string? FotoUrl { get; set; }

    public byte Estado { get; set; }

    public DateTime? FechaRevision { get; set; }

    public int IdSolicitud { get; set; }

    public string CodigoSolicitud { get; set; } = string.Empty;

    public int IdSolicitante { get; set; }

    public string Solicitante { get; set; } = string.Empty;

    public string Modelo { get; set; } = string.Empty;

    public string? CodigoInventario { get; set; }

    public string CondicionEntrega { get; set; } = string.Empty;

    public string? CondicionDevolucion { get; set; }

    public List<SancionRelacionadaDto> Sanciones { get; set; } = [];
}
