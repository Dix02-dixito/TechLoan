using System.ComponentModel.DataAnnotations;

namespace TechLoan.Api.Models;

public class EquipoActualizacionDto
{
    [Range(1, int.MaxValue)] public int IdModelo { get; set; }
    [Required, StringLength(100)] public string Ubicacion { get; set; } = string.Empty;
}