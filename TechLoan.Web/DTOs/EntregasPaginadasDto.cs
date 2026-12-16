namespace TechLoan.Web.DTOs
{
    public class EntregasPaginadasDto
    {
        public int Pagina { get; set; }
        public int RegistrosPorPagina { get; set; }
        public int TotalRegistros { get; set; }
        public int TotalPaginas { get; set; }
        public List<EntregaPendienteDto> Datos { get; set; } = [];
    }
}
