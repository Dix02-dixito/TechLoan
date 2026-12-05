namespace TechLoan.Web.Models
{
    public class Persona
    {
        public int IdPersona { get; set; }
        public string Dni { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public string CorreoInstitucional { get; set; } = string.Empty;
        public RolUsuario TipoPersona { get; set; }
        public bool Activo { get; set; }
    }
}
