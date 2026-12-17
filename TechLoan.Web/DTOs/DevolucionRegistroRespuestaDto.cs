namespace TechLoan.Web.DTOs;

public class DevolucionRegistroRespuestaDto
{
    public int IdPrestamo { get; set; }

    public int MinutosAtraso { get; set; }

    public int IncidenciasRegistradas { get; set; }
}