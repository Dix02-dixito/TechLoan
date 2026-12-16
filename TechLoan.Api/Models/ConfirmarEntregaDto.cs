using System.ComponentModel.DataAnnotations;

namespace TechLoan.Api.Models;

public class ConfirmarEntregaDto
{
    [Required, StringLength(300)] public string CondicionEntrega { get; set; } = string.Empty;
    [StringLength(300)] public string? AccesoriosEntrega { get; set; }
    [StringLength(300)] public string? FotoEntregaUrl { get; set; }
}
