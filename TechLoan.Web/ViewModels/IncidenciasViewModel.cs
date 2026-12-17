using TechLoan.Web.DTOs;

namespace TechLoan.Web.ViewModels;

public class IncidenciasViewModel
{
    public string? Busqueda { get; set; }

    public byte? Estado { get; set; }

    public int Pagina { get; set; } = 1;

    public int RegistrosPorPagina { get; set; } = 10;

    public int TotalRegistros { get; set; }

    public int TotalPaginas { get; set; }

    public List<IncidenciaListadoDto> Incidencias
    { get; set; } = [];

    public string? MensajeError { get; set; }
}