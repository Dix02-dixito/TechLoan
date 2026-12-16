using TechLoan.Web.DTOs;

namespace TechLoan.Web.ViewModels;

public class DevolucionesViewModel
{
    public string? Busqueda { get; set; }

    public bool SoloVencidos { get; set; }

    public int Pagina { get; set; } = 1;

    public int RegistrosPorPagina { get; set; } = 10;

    public int TotalRegistros { get; set; }

    public int TotalPaginas { get; set; }

    public List<DevolucionListadoDto> Devoluciones
    { get; set; } = [];

    public string? MensajeError { get; set; }
}