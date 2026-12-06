
namespace TechLoan.Web.DTOs
{
    public class UsuarioRegistroDto
    {
        public string Dni { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public byte TipoPersona { get; set; }
        public string Codigo { get; set; } = string.Empty;
    }
}
