namespace TechLoan.Web.Models
{
    public class Docente
    {
        public int IdDocente { get; set; }
        public int IdPersona { get; set; }
        public string CodigoDocente { get; set; } = string.Empty;
        public bool ActivoEnPadron { get; set; }
    }
}
