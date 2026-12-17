namespace TechLoan.Api.Models
{
    public class CatalogoPaginadoDto
    {
        public int Pagina { get; set; }
        public int RegistrosPorPagina { get; set; }
        public int TotalRegistros { get; set; }
        public int TotalPaginas { get; set; }
        public List<CatalogoEquipoDto> Datos { get; set; } = [];
    }
}