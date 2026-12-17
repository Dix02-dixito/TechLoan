using System.ComponentModel.DataAnnotations;

namespace TechLoan.Api.Models;

public class AprobarSolicitudDto
{
    [Range(1, int.MaxValue)] public int IdEquipo { get; set; }
    [Required, StringLength(100)] public string LugarRecojo { get; set; } = string.Empty;
}