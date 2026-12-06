using System.ComponentModel.DataAnnotations;

namespace TechLoan.Api.Models
{
    public class RecuperarConfirmarDto
    {
        [Required, EmailAddress, StringLength(120)] public string Correo { get; set; } = string.Empty;
        [Required, RegularExpression(@"^\d{6}$")] public string CodigoVerificacion { get; set; } = string.Empty;
        [Required, RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d).{8,100}$")] public string ContrasenaNueva { get; set; } = string.Empty;
    }
}
