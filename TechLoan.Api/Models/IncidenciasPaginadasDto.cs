namespace TechLoan.Api.Models;

public class IncidenciasPaginadasDto
{
    public int Pagina { get; set; }

    public int RegistrosPorPagina { get; set; }

    public int TotalRegistros { get; set; }

    public int TotalPaginas { get; set; }

    public List<IncidenciaListadoDto> Datos { get; set; } = [];
}
