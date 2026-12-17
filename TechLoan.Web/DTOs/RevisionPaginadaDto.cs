namespace TechLoan.Web.DTOs
{
    public class RevisionPaginadaDto
    {
        public int Pagina { get; set; }
        public int RegistrosPorPagina { get; set; }
        public int TotalRegistros { get; set; }
        public int TotalPaginas { get; set; }
        public List<RevisionListadoDto> Datos { get; set; } = [];
    }
}
