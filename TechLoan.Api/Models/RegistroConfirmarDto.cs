using System.ComponentModel.DataAnnotations;

namespace TechLoan.Api.Models
{
    public class RegistroConfirmarDto
    {
        [Required, StringLength(20)] public string Codigo { get; set; } = string.Empty;
        [Required, EmailAddress, StringLength(120)] public string Correo { get; set; } = string.Empty;
        [Required, RegularExpression(@"^\d{6}$")] public string CodigoVerificacion { get; set; } = string.Empty;
        [Required, RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d).{8,100}$")] public string Contrasena { get; set; } = string.Empty;
    }
}
