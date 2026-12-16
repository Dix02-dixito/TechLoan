using System.ComponentModel.DataAnnotations;

namespace TechLoan.Api.Models;

public class SancionAnulacionDto
{
    [Required(ErrorMessage = "motivo de anulacion obligatorio")]
    [StringLength(300, ErrorMessage = " el motivo como maximo son 300 caracteres ")]
    public string Motivo { get; set; } = string.Empty;
}