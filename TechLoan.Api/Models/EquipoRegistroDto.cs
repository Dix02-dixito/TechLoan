using System.ComponentModel.DataAnnotations;

namespace TechLoan.Api.Models;

public class EquipoRegistroDto
{
    [Range(1, int.MaxValue)] public int IdModelo { get; set; }
    [Required, StringLength(20)] public string CodigoInventario { get; set; } = string.Empty;
    [Required, StringLength(100)] public string Ubicacion { get; set; } = string.Empty;
}
