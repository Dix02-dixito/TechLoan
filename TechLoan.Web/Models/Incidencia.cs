namespace TechLoan.Web.Models
{
    public class Incidencia
    {
        public int IdIncidencia { get; set; }
        public int IdPrestamo { get; set; }
        public TipoIncidencia Tipo { get; set; }
        public DateTime FechaRegistro { get; set; }
        public string? Observacion { get; set; }
        public string? FotoUrl { get; set; }
        public EstadoIncidencia Estado { get; set; }
        public int IdRegistradoPor { get; set; }
        public int? IdRevisadoPor { get; set; }
        public DateTime? FechaRevision { get; set; }
    }
}
