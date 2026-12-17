namespace TechLoan.Web.DTOs;

public class IncidenciaListadoDto
{
    public int IdIncidencia { get; set; }

    public byte Tipo { get; set; }

    public DateTime FechaRegistro { get; set; }

    public byte Estado { get; set; }

    public string CodigoSolicitud { get; set; } = string.Empty;

    public string Solicitante { get; set; } = string.Empty;

    public string Modelo { get; set; } = string.Empty;

    public string? CodigoInventario { get; set; }
}