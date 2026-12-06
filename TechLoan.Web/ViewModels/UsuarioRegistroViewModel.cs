using System.ComponentModel.DataAnnotations;
using TechLoan.Web.Models;

namespace TechLoan.Web.ViewModels
{
    public class UsuarioRegistroViewModel
    {
        [Required(ErrorMessage = "Selecciona el tipo de persona.")]
        [Display(Name = "Tipo")]
        public RolUsuario? TipoPersona { get; set; }

        [Required(ErrorMessage = "Ingresa el código.")]
        [StringLength(20, ErrorMessage = "Máximo 20 caracteres.")]
        [Display(Name = "Código")]
        public string Codigo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingresa el DNI.")]
        [RegularExpression(@"^\d{8}$", ErrorMessage = "El DNI debe tener 8 dígitos.")]
        public string Dni { get; set; } = string.Empty;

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
