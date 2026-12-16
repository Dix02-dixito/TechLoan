namespace TechLoan.Api.Models;

public class UnidadDisponibleDto
{
    public int IdEquipo { get; set; }
    public string CodigoInventario { get; set; } = string.Empty;
    public string Ubicacion { get; set; } = string.Empty;
} //Esta clase utilizará el procedimiento almacenado usp_ListarUnidadesDisponibles