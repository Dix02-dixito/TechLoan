namespace TechLoan.Api.Models;

public class DashboardEncargadoDto
{
    public int EnRevision { get; set; }
    public int PorRecoger { get; set; }
    public int PrestamosActivos { get; set; }
    public int PrestamosVencidos { get; set; }
} //Esta clase utilizará el procedimiento almacenado usp_DashboardEncargado