namespace TechLoan.Web.Models
{
    public class Sancion
    {
        public int IdSancion { get; set; }
        public int IdIncidencia { get; set; }
        public int IdPersona { get; set; }
        public TipoSancion Tipo { get; set; }
        public string Motivo { get; set; } = string.Empty;
        public DateTime FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public DateTime? FechaAnulacion { get; set; }
        public string? MotivoAnulacion { get; set; }
        public int IdAplicadoPor { get; set; }
        public int? IdAnuladoPor { get; set; }
    }
}
