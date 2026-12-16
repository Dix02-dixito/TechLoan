namespace TechLoan.Api.Models;

public class DashboardAdministradorDto
{
    public DashboardEncargadoDto Solicitudes { get; set; } = new();
    public int EquiposEnInventario { get; set; }
    public int EquiposEnMantenimiento { get; set; }
    public int IncidenciasPendientes { get; set; }
    public List<ModeloPedidoDto> MasPedidos { get; set; } = [];
    public List<ModeloPedidoDto> MenosPedidos { get; set; } = [];
} //Esta clase utilizará el procedimiento almacenado usp_DashboardAdministrador