namespace TechLoan.Api.Models;

public class EquipoListadoDto
{
    public int IdEquipo { get; set; }
    public string CodigoInventario { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public string Marca { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public string Ubicacion { get; set; } = string.Empty;
    public byte EstadoTecnico { get; set; }
    public string EstadoActual { get; set; } = string.Empty;
} //Esta clase utilizará el procedimiento almacenado usp_ListarEquipos