using System.ComponentModel.DataAnnotations;

namespace TechLoan.Web.ViewModels
{
    public class EntregaFormViewModel
    {
        public int IdSolicitud { get; set; }

        [Required(ErrorMessage = "Registra la condición en que se entrega el equipo.")]
        [StringLength(300, ErrorMessage = "La condición no puede superar los 300 caracteres.")]
        [Display(Name = "Condición del equipo")]
        public string CondicionEntrega { get; set; } = string.Empty;

        [StringLength(300, ErrorMessage = "Los accesorios no pueden superar los 300 caracteres.")]
        [Display(Name = "Accesorios incluidos")]
        public string? AccesoriosEntrega { get; set; }

        [StringLength(300, ErrorMessage = "La URL no puede superar los 300 caracteres.")]
        [Url(ErrorMessage = "Ingresa una URL válida (https://...).")]
        [Display(Name = "Foto del equipo")]
        public string? FotoEntregaUrl { get; set; }

        // Casilla de control: el encargado confirma que revisó el carné institucional.
        public bool ConfirmoIdentidad { get; set; }
    }
}
