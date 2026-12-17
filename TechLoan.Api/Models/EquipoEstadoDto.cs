using System.ComponentModel.DataAnnotations;

namespace TechLoan.Api.Models;

public class EquipoEstadoDto
{
    [Range(1, 3)] public byte EstadoTecnico { get; set; } //1 Operativo, 2 En mantenimiento, 3 Dado de baja
}