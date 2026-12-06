using System.ComponentModel.DataAnnotations;

namespace TechLoan.Web.DTOs
{
    public class RegistroConfirmarDto
    {
        public string Codigo { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string CodigoVerificacion { get; set; } = string.Empty;
        public string Contrasena { get; set; } = string.Empty;
    }
}
