namespace TechLoan.Api.Models
{
    public class UsuarioDetalleDto
    {
        public int IdPersona { get; set; }
        public string Dni { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public string CorreoInstitucional { get; set; } = string.Empty;
        public byte TipoPersona { get; set; }
        public bool Activo { get; set; }
        public string? Codigo { get; set; }
        public bool TieneCuenta { get; set; }
    }
}
