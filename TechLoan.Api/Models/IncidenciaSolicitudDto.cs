namespace TechLoan.Api.Models
{
    public class IncidenciaSolicitudDto
    {
        public int IdIncidencia { get; set; }
        public byte TipoIncidencia { get; set; }
        public string? Observacion { get; set; }
        public int? IdSancion { get; set; }
        public byte? TipoSancion { get; set; }
        public string? MotivoSancion { get; set; }
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public DateTime? FechaAnulacion { get; set; }
    }
}