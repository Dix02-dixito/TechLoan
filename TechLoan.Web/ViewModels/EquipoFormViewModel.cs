using System.ComponentModel.DataAnnotations;

namespace TechLoan.Web.ViewModels
{
    public class EquipoFormViewModel
    {
        public int IdEquipo { get; set; }

        [Required(ErrorMessage = "Selecciona el modelo del equipo.")]
        [Range(1, int.MaxValue, ErrorMessage = "Selecciona el modelo del equipo.")]
        [Display(Name = "Modelo")]
        public int? IdModelo { get; set; }

        [Required(ErrorMessage = "Ingresa el código de inventario.")]
        [StringLength(20, ErrorMessage = "El código no puede superar los 20 caracteres.")]
        [Display(Name = "Código de inventario")]
        public string CodigoInventario { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingresa la ubicación de la unidad.")]
        [StringLength(100, ErrorMessage = "La ubicación no puede superar los 100 caracteres.")]
        [Display(Name = "Ubicación")]
        public string Ubicacion { get; set; } = string.Empty;
    }
}
