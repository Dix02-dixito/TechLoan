namespace TechLoan.Web.DTOs
{
    public class DashboardUsuarioDto
    {
        public int EnRevision { get; set; }
        public int PorRecoger { get; set; }
        public int PrestamosActivos { get; set; }

        public List<SolicitudDashboardDto> Solicitudes { get; set; } = [];
        public List<AvisoUsuarioDto> Avisos { get; set; } = [];
    }
}