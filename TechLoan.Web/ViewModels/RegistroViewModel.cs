using System.ComponentModel.DataAnnotations;

namespace TechLoan.Web.ViewModels
{
    public class RegistroViewModel
    {
        [Required(ErrorMessage = "Ingresa tu código.")]
        [StringLength(20, ErrorMessage = "Máximo 20 caracteres.")]
        [Display(Name = "Código de estudiante o docente")]
        public string Codigo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingresa tu correo institucional.")]
        [EmailAddress(ErrorMessage = "El correo no tiene un formato válido.")]
        [Display(Name = "Correo institucional")]
        public string Correo { get; set; } = string.Empty;
    }
}
