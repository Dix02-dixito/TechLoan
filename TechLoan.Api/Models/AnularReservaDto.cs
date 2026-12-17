using System.ComponentModel.DataAnnotations;

namespace TechLoan.Api.Models;

public class AnularReservaDto
{
    [Required, StringLength(300)] public string Motivo { get; set; } = string.Empty;
}
