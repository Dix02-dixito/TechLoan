using System.ComponentModel.DataAnnotations;
using TechLoan.Web.DTOs;

namespace TechLoan.Web.ViewModels;

public class DevolucionRegistroViewModel
{
    public int IdSolicitud { get; set; }

    public EntregaDetalleDto? Entrega { get; set; }

    [Required(ErrorMessage = "Ingrese la condición del equipo.")]
    [StringLength(300)]
    [Display(Name = "Condición de devolución")]
    public string CondicionDevolucion { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingrese los accesorios recibidos.")]
    [StringLength(300)]
    [Display(Name = "Accesorios recibidos")]
    public string AccesoriosRecibidos { get; set; } = string.Empty;

    [Display(Name = "Daño nuevo")]
    public bool DanoNuevo { get; set; }

    [Display(Name = "Accesorio faltante")]
    public bool AccesorioFaltante { get; set; }

    [Display(Name = "El daño afecta al funcionamiento")]
    public bool DanoAfectaFuncionamiento { get; set; }

    [StringLength(500)]
    [Display(Name = "Observaciones")]
    public string? Observacion { get; set; }

    [Display(Name = "Fotografía de la incidencia")]
    public IFormFile? Foto { get; set; }

    public string? MensajeError { get; set; }
}