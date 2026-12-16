using System.ComponentModel.DataAnnotations;
using TechLoan.Web.DTOs;

namespace TechLoan.Web.ViewModels;

public class SancionRegistroViewModel
{
    public int IdIncidencia { get; set; }

    public IncidenciaDetalleDto? Incidencia { get; set; }

    [Required(ErrorMessage = "seleccione un tipo de sancion")]
    [Range(1, 2, ErrorMessage = "el tipo de sancion es invalido")]
    [Display(Name = "tipo de sancion")]
    public byte? Tipo { get; set; }

    [Required(ErrorMessage = "ingrese el motivo de la sancion")]
    [StringLength(300, ErrorMessage = "el motivo admite hasta 300 caracteres")]
    [Display(Name = "motivo")]
    public string Motivo { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "los dias deben ser mayores a cero")]
    [Display(Name = "cantidad de dias")]
    public int? Dias { get; set; }

    public string? MensajeError { get; set; }
}