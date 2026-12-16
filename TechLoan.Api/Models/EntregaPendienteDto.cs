namespace TechLoan.Api.Models;

public class EntregaPendienteDto
{
    public int IdSolicitud { get; set; }
    public string CodigoSolicitud { get; set; } = string.Empty;
    public string Solicitante { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public string? CodigoInventario { get; set; }
    public DateTime RecojoProgramado { get; set; }
    public DateTime DevolucionLimite { get; set; }
    public string? LugarRecojo { get; set; }
} //Esta clase utilizará el procedimiento almacenado usp_ListarEntregasPendientes
