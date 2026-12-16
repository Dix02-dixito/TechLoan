using System.ComponentModel.DataAnnotations;

namespace TechLoan.Api.Models;

public class SancionRegistroDto
{
    [Range(1, int.MaxValue, ErrorMessage = "debes seleccionar una incidencia valida")]
    public int IdIncidencia { get; set; }

    [Range(1, 2, ErrorMessage = "debe ser entre 1 o 2")]
    public byte Tipo { get; set; }

    [Required(ErrorMessage = " el motivo es obligatorio")]
    [StringLength(300)]
    public string Motivo { get; set; } = string.Empty;

    [Range(1,int.MaxValue, ErrorMessage = "la cantidad de dias debe ser mayor a 0")]
    public int? Dias { get; set; }
}
