using System.ComponentModel.DataAnnotations;

namespace TechLoan.Api.Models
{
    public class CambiarContrasenaDto
    {
        [Required, StringLength(100)] public string ContrasenaActual { get; set; } = string.Empty;
        [Required, RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d).{8,100}$")] public string ContrasenaNueva { get; set; } = string.Empty;
    }
}
