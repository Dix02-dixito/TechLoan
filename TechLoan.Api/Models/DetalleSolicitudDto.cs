
namespace TechLoan.Api.Models
{
    public class DetalleSolicitudDto
    {
        public int IdSolicitud { get; set; }
        public string CodigoSolicitud { get; set; } = string.Empty;
        public int IdSolicitante { get; set; }
        public string Solicitante { get; set; } = string.Empty;
        public int IdModelo { get; set; }
        public string Modelo { get; set; } = string.Empty;
        public int? IdEquipoAsignado { get; set; }
        public string? CodigoInventario { get; set; }
        public DateTime FechaRegistro { get; set; }
        public DateTime RecojoProgramado { get; set; }
        public DateTime DevolucionLimite { get; set; }
        public byte Estado { get; set; }
        public bool EstaVencida { get; set; }
        public bool DevueltoConAtraso { get; set; }
        public bool DevueltoConIncidencia { get; set; }
        public string Motivo { get; set; } = string.Empty;
        public string? LugarRecojo { get; set; }
        public string? MotivoCierre { get; set; }
        public DateTime? FechaEntregaReal { get; set; }
        public string? CondicionEntrega { get; set; }
        public string? AccesoriosEntrega { get; set; }
        public string? FotoEntregaUrl { get; set; }
        public DateTime? FechaDevolucionReal { get; set; }
        public string? CondicionDevolucion { get; set; }
        public string? AccesoriosDevolucion { get; set; }
        public int MinutosAtraso { get; set; }
        public List<IncidenciaSolicitudDto> Incidencias { get; set; } = [];
    }
}
