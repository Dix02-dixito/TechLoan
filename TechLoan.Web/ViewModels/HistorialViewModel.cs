using TechLoan.Web.DTOs;

namespace TechLoan.Web.ViewModels
{
    public class HistorialViewModel
    {
        public List<SolicitudListadoDto> Solicitudes { get; set; } = [];

        public List<PrestamoListadoDto> Prestamos { get; set; } = [];
    }
}
