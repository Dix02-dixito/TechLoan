using TechLoan.Web.DTOs;

namespace TechLoan.Web.ViewModels
{
    public class PanelViewModel
    {
        public bool EsAdministrador { get; set; }
        public DashboardEncargadoDto Solicitudes { get; set; } = new();
        public int EquiposEnInventario { get; set; }
        public int EquiposEnMantenimiento { get; set; }
        public int IncidenciasPendientes { get; set; }
        public List<ModeloPedidoDto> MasPedidos { get; set; } = [];
        public List<ModeloPedidoDto> MenosPedidos { get; set; } = [];
    }
}