namespace TechLoan.Web.DTOs;

public class DevolucionRegistroDto
{
    public string AccesoriosRecibidos { get; set; } = string.Empty;

    public string CondicionDevolucion { get; set; } = string.Empty;

    public bool DanoNuevo { get; set; }

    public bool AccesorioFaltante { get; set; }

    public bool DanoAfectaFuncionamiento { get; set; }

    public string? Observacion { get; set; }

    public string? FotoUrl { get; set; }
}