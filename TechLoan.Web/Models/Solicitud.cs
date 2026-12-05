namespace TechLoan.Web.Models
{
    public class Solicitud
    {
        public int IdSolicitud { get; set; }
        public string CodigoSolicitud { get; set; } = string.Empty;
        public int IdSolicitante { get; set; }
        public int IdModelo { get; set; }
        public int? IdEquipoAsignado { get; set; }
        public string Motivo { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; }
        public DateTime RecojoProgramado { get; set; }
        public DateTime DevolucionLimite { get; set; }
        public string? LugarRecojo { get; set; }
        public EstadoSolicitud Estado { get; set; }
        public string? MotivoCierre { get; set; }
        public int? IdAtendidoPor { get; set; }
        public int? IdCerradoPor { get; set; }
    }
}
