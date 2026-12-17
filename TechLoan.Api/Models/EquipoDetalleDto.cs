namespace TechLoan.Api.Models;

public class EquipoDetalleDto
{
    public int IdEquipo { get; set; }
    public string CodigoInventario { get; set; } = string.Empty;
    public string Ubicacion { get; set; } = string.Empty;
    public byte EstadoTecnico { get; set; }
    public string EstadoActual { get; set; } = string.Empty;
    public int IdModelo { get; set; }
    public string Modelo { get; set; } = string.Empty;
    public string Marca { get; set; } = string.Empty;
    public string? FotoUrl { get; set; }
    public string? Accesorios { get; set; }
    public string Categoria { get; set; } = string.Empty;
} //Esta clase utilizará el procedimiento almacenado usp_ObtenerEquipo