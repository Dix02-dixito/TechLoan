namespace TechLoan.Web.Models
{
    public class Equipo
    {
        public int IdEquipo { get; set; }
        public int IdModelo { get; set; }
        public string CodigoInventario { get; set; } = string.Empty;
        public string Ubicacion { get; set; } = string.Empty;
        public EstadoTecnicoEquipo EstadoTecnico { get; set; }
    }// Unidad fisica de un modelo (ej. PRO-003).
}
