using System.ComponentModel.DataAnnotations;

namespace TechLoan.Api.Models;
//Recibe los datos que envie el encargado o admin//
public class DevolucionRegistroDto
{
    [Required, StringLength(300)]
    public string AccesoriosRecibidos { get; set; } = string.Empty;

    [Required, StringLength(300)]
    public string CondicionDevolucion { get; set; } = string.Empty;

    public bool DanoNuevo { get; set; }
    public bool AccesorioFaltante { get; set; }
    public bool DanoAfectaFuncionamiento { get; set; }

    [StringLength(500)]
    public string? Observacion { get; set; }

    [StringLength(500)]
    public string? FotoUrl { get; set; }



}
