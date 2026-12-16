namespace TechLoan.Web.DTOs
{
    public class SancionDetalleDto
    {
        public int IdSancion { get; set; }
        public int IdIncidencia { get; set; }
        public int IdPersona { get; set; }
        public string Usuario { get; set; } = string.Empty;
        public byte Tipo { get; set; }
        public string Motivo { get; set; } = string.Empty;
        public DateTime FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public DateTime? FechaAnulacion { get; set; }
        public string? MotivoAnulacion { get; set; }
        public byte EstadoSancion { get; set; }
        public int IdSolicitud { get; set; }
        public string CodigoSolicitud { get; set; } = string.Empty;
    }
}