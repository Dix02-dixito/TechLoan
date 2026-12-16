namespace TechLoan.Api.Models;

public class SancionRelacionadaDto
{
    public int IdSancion { get; set; }
    public byte Tipo { get; set; }
    public string Motivo { get; set; } = string.Empty;
    public DateTime FechaInicio { get; set; }
    public DateTime? FechaFin { get; set; }
    public byte EstadoSancion { get; set; }
    public DateTime? FechaAnulacion { get; set; }
    public string? MotivoAnulacion { get; set; }


}
