namespace TechLoan.Api.Models;

public class RevisionListadoDto
{
    public int IdSolicitud { get; set; }
    public string CodigoSolicitud { get; set; } = string.Empty;
    public string Solicitante { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public DateTime FechaRegistro { get; set; }
    public DateTime RecojoProgramado { get; set; }
    public DateTime DevolucionLimite { get; set; }
    public byte Estado { get; set; } //1 En revisión, 2 Aprobada, 3 Entregada, 4 Devuelta, 5 Rechazada, 6 Cancelada, 7 Reserva anulada
    public bool EstaVencida { get; set; }
} //Esta clase utilizará el procedimiento almacenado usp_ListarSolicitudes