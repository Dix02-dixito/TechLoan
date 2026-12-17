namespace TechLoan.Web.DTOs
{
    public class RevisionListadoDto
    {
        public int IdSolicitud { get; set; }
        public string CodigoSolicitud { get; set; } = string.Empty;
        public string Solicitante { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; }
        public DateTime RecojoProgramado { get; set; }
        public DateTime DevolucionLimite { get; set; }
        public byte Estado { get; set; }
        public bool EstaVencida { get; set; }
    }
}
