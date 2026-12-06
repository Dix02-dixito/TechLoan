using System.ComponentModel.DataAnnotations;

namespace TechLoan.Api.Models
{
    public class EncargadoRegistroDto
    {
        [Required, RegularExpression(@"^\d{8}$")] public string Dni { get; set; } = string.Empty;
        [Required, StringLength(80)] public string Nombres { get; set; } = string.Empty;
        [Required, StringLength(80)] public string Apellidos { get; set; } = string.Empty;
        [Required, EmailAddress, StringLength(120)] public string Correo { get; set; } = string.Empty;
        [Required, StringLength(100, MinimumLength = 8)] public string ContrasenaTemporal { get; set; } = string.Empty;

    }
}
