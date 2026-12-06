using System.ComponentModel.DataAnnotations;

namespace TechLoan.Api.Models
{
    public class UsuarioRegistroDto
    {
        [Required, RegularExpression(@"^\d{8}$")] public string Dni { get; set; } = string.Empty;
        [Required, StringLength(80)] public string Nombres { get; set; } = string.Empty;
        [Required, StringLength(80)] public string Apellidos { get; set; } = string.Empty;
        [Required, EmailAddress, StringLength(120)] public string Correo { get; set; } = string.Empty;
        [Range(1, 2)] public byte TipoPersona { get; set; }
        [Required, StringLength(20)] public string Codigo { get; set; } = string.Empty;
    }
}
