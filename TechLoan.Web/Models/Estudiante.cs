namespace TechLoan.Web.Models
{
    public class Estudiante
    {
        public int IdEstudiante { get; set; }
        public int IdPersona { get; set; }
        public string CodigoEstudiante { get; set; } = string.Empty;
        public bool ActivoEnPadron { get; set; }
    }
}
