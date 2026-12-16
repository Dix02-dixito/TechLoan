namespace TechLoan.Web.DTOs
{
    public class EquiposPaginadosDto
    {
        public int Pagina { get; set; }
        public int RegistrosPorPagina { get; set; }
        public int TotalRegistros { get; set; }
        public int TotalPaginas { get; set; }
        public List<EquipoListadoDto> Datos { get; set; } = [];
    }
}
