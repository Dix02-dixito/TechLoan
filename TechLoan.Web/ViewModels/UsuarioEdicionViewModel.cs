using System.ComponentModel.DataAnnotations;
using TechLoan.Web.Models;

namespace TechLoan.Web.ViewModels
{
    public class UsuarioEdicionViewModel
    {
        public int IdPersona { get; set; }
        public string Dni { get; set; } = string.Empty;
        public string Codigo { get; set; } = string.Empty;
        public RolUsuario Rol { get; set; }

        [Required(ErrorMessage = "Ingresa los nombres.")]
        [StringLength(80)]
        public string Nombres { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingresa los apellidos.")]
        [StringLength(80)]
        public string Apellidos { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingresa el correo institucional.")]
        [EmailAddress(ErrorMessage = "El correo no tiene un formato válido.")]
        [Display(Name = "Correo institucional")]
        public string Correo { get; set; } = string.Empty;
    }
}
