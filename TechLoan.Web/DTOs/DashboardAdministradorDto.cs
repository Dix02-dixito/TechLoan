namespace TechLoan.Web.DTOs
{
    public class DashboardAdministradorDto
    {
        public DashboardEncargadoDto Solicitudes { get; set; } = new();
        public int EquiposEnInventario { get; set; }
        public int EquiposEnMantenimiento { get; set; }
        public int IncidenciasPendientes { get; set; }
        public List<ModeloPedidoDto> MasPedidos { get; set; } = [];
        public List<ModeloPedidoDto> MenosPedidos { get; set; } = [];
    }
}
