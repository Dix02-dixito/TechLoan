using System.ComponentModel.DataAnnotations;

namespace TechLoan.Web.ViewModels
{
    public class EncargadoRegistroViewModel
    {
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

        [Required(ErrorMessage = "Ingresa la contraseña temporal.")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Debe tener al menos 8 caracteres.")]
        [Display(Name = "Contraseña temporal")]
        public string ContrasenaTemporal { get; set; } = string.Empty;
    }
}
