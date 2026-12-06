namespace TechLoan.Web.Models
{
    public class CodigoVerificacion
    {
        public int IdVerificacion { get; set; }
        public int IdPersona { get; set; }
        public PropositoCodigo Proposito { get; set; }
        public string CodigoHash { get; set; } = string.Empty;
        public DateTime FechaVencimiento { get; set; }
        public DateTime? FechaUso { get; set; }
        public byte IntentosFallidos { get; set; }
    }
}
