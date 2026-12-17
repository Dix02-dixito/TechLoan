namespace TechLoan.Api.Models;

public class DevolucionesPaginadasDto
{
    public int Pagina { get; set; }

    public int RegistrosPorPagina { get; set; }

    public int TotalRegistros { get; set; }

    public int TotalPaginas { get; set; }

    public List<DevolucionListadoDto> Datos { get; set; } = [];
}