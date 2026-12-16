using System.ComponentModel.DataAnnotations;
using TechLoan.Web.DTOs;

namespace TechLoan.Web.ViewModels
{
    public class SancionAnulacionViewModel
    {
        public int IdSancion { get; set; }

        [Required(ErrorMessage = "debe ingresar el motivo de anulacion")]
        [StringLength(300, ErrorMessage = "el motivo no debe superar los 300 caracteres")]
        public string Motivo { get; set; } = string.Empty;

        public SancionDetalleDto? Sancion { get; set; }
    }
}