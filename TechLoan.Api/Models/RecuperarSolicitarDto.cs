using System.ComponentModel.DataAnnotations;

namespace TechLoan.Api.Models
{
    public class RecuperarSolicitarDto
    {
        [Required, EmailAddress, StringLength(120)] public string Correo { get; set; } = string.Empty;
    }
}
