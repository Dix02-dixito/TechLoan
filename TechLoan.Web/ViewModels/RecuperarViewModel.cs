using System.ComponentModel.DataAnnotations;

namespace TechLoan.Web.ViewModels
{
    public class RecuperarViewModel
    {
        [Required(ErrorMessage = "Ingresa tu correo institucional.")]
        [EmailAddress(ErrorMessage = "El correo no tiene un formato válido.")]
        [Display(Name = "Correo institucional")]
        public string Correo { get; set; } = string.Empty;
    }
}
