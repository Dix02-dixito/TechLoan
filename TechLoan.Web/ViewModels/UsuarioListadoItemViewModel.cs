using TechLoan.Web.Models;

namespace TechLoan.Web.ViewModels
{
    public class UsuarioListadoItemViewModel
    {
        public int IdPersona { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Dni { get; set; } = string.Empty;
        public string NombreCompleto { get; set; } = string.Empty;
        public string CorreoInstitucional { get; set; } = string.Empty;
        public RolUsuario Rol { get; set; }
        public bool Activo { get; set; }
        public bool TieneCuenta { get; set; }
    }
}
