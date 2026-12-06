using System.ComponentModel.DataAnnotations;
using TechLoan.Web.Models;

namespace TechLoan.Web.ViewModels
{
    public class MiCuentaViewModel
    {
        // Datos de solo lectura: se cargan desde la Api, no vienen del formulario
        public string? NombreCompleto { get; set; }
        public string? Dni { get; set; }
        public string? Codigo { get; set; }
        public string? Correo { get; set; }
        public RolUsuario Rol { get; set; }
        public bool DebeCambiarContrasena { get; set; }

        [Required(ErrorMessage = "Ingresa tu contraseña actual.")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña actual")]
        public string ContrasenaActual { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingresa una contraseña nueva.")]
        [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d).{8,100}$",
            ErrorMessage = "Debe tener al menos 8 caracteres, con letras y números.")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña nueva")]
        public string ContrasenaNueva { get; set; } = string.Empty;

        [Required(ErrorMessage = "Repite la contraseña nueva.")]
        [Compare(nameof(ContrasenaNueva), ErrorMessage = "Las contraseñas no coinciden.")]
        [DataType(DataType.Password)]
        [Display(Name = "Repetir contraseña nueva")]
        public string ConfirmarContrasena { get; set; } = string.Empty;
    }
}
