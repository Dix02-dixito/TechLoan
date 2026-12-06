using System.ComponentModel.DataAnnotations;

namespace TechLoan.Web.DTOs
{
    public class RecuperarConfirmarDto
    {
        public string Correo { get; set; } = string.Empty;
        public string CodigoVerificacion { get; set; } = string.Empty;
        public string ContrasenaNueva { get; set; } = string.Empty;
    }
}
