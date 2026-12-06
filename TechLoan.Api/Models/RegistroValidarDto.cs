using System.ComponentModel.DataAnnotations;

namespace TechLoan.Api.Models
{
    public class RegistroValidarDto
    {
        [Required, StringLength(20)] public string Codigo { get; set; } = string.Empty;
        [Required, EmailAddress, StringLength(120)] public string Correo { get; set; } = string.Empty;
    }
}
