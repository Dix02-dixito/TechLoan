namespace TechLoan.Api.Models
{
    public class UsuariosPaginadosDto
    {
        public int Pagina { get; set; }
        public int RegistrosPorPagina { get; set; }
        public int TotalRegistros { get; set; }
        public int TotalPaginas { get; set; }
        public List<UsuarioListadoDto> Datos { get; set; } = [];
    }
}
