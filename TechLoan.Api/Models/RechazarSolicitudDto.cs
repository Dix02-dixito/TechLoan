using System.ComponentModel.DataAnnotations;

namespace TechLoan.Api.Models;

public class RechazarSolicitudDto
{
    [Required, StringLength(300)] public string Motivo { get; set; } = string.Empty;
}