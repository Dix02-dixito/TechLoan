using System.ComponentModel.DataAnnotations;

namespace TechLoan.Api.Models
{
    public class UsuarioActualizacionDto
    {
        [Required, StringLength(80)] public string Nombres { get; set; } = string.Empty;
        [Required, StringLength(80)] public string Apellidos { get; set; } = string.Empty;
        [Required, EmailAddress, StringLength(120)] public string Correo { get; set; } = string.Empty;
    }
}
