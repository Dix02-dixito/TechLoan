using System.ComponentModel.DataAnnotations;

namespace TechLoan.Web.ViewModels
{
    public class RegistroConfirmarViewModel
    {
        [Required] public string Codigo { get; set; } = string.Empty;
        [Required] public string Correo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingresa el código que recibiste.")]
        [RegularExpression(@"^\d{6}$", ErrorMessage = "El código tiene 6 dígitos.")]
        [Display(Name = "Código de verificación")]
        public string CodigoVerificacion { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingresa una contraseña.")]
        [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d).{8,100}$",
            ErrorMessage = "Debe tener al menos 8 caracteres, con letras y números.")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string Contrasena { get; set; } = string.Empty;

        [Required(ErrorMessage = "Repite la contraseña.")]
        [Compare(nameof(Contrasena), ErrorMessage = "Las contraseñas no coinciden.")]
        [DataType(DataType.Password)]
        [Display(Name = "Repetir contraseña")]
        public string ConfirmarContrasena { get; set; } = string.Empty;
    }
}
