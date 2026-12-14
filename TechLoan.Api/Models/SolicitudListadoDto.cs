namespace TechLoan.Api.Models
{
    public class SolicitudListadoDto
    {
        public int IdSolicitud { get; set; }
        public string CodigoSolicitud { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public string? CodigoInventario { get; set; }
        public DateTime FechaRegistro { get; set; }
        public DateTime RecojoProgramado { get; set; }
        public DateTime DevolucionLimite { get; set; }
        public byte Estado { get; set; }
        public bool EstaVencida { get; set; }
        public bool DevueltoConAtraso { get; set; }
        public bool DevueltoConIncidencia { get; set; }
    }
}