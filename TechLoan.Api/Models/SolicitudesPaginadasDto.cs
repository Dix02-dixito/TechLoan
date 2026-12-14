namespace TechLoan.Api.Models
{
    public class SolicitudesPaginadasDto
    {
        public int Pagina { get; set; }
        public int RegistrosPorPagina { get; set; }
        public int TotalRegistros { get; set; }
        public int TotalPaginas { get; set; }
        public List<SolicitudListadoDto> Datos { get; set; } = [];
    }
}