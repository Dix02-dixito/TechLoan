namespace TechLoan.Api.Models;

public class SancionListadoDto
{
    public int IdSancion { get; set; }

    public string Usuario { get; set; } = string.Empty;

    public string CodigoSolicitud { get; set; } = string.Empty;

    public byte Tipo { get; set; }

    public string Motivo { get; set; } = string.Empty;

    public DateTime FechaInicio { get; set; }

    public DateTime? FechaFin { get; set; }

    public byte EstadoSancion { get; set; }
}
