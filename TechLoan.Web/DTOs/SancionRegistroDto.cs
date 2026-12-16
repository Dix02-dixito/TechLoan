namespace TechLoan.Web.DTOs;

public class SancionRegistroDto
{
    public int IdIncidencia { get; set; }
    public byte Tipo { get; set; }
    public string Motivo { get; set; } = string.Empty;
    public int? Dias { get; set; }
}