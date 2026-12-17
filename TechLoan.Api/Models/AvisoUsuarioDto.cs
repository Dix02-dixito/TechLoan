namespace TechLoan.Api.Models
{
    public class AvisoUsuarioDto
    {
        public string Motivo { get; set; } = string.Empty;
        public DateTime? HastaCuando { get; set; }
        public string Detalle { get; set; } = string.Empty;
    }
}