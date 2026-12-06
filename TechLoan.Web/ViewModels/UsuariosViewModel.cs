namespace TechLoan.Web.ViewModels
{
    public class UsuariosViewModel
    {
        public List<UsuarioListadoItemViewModel> Usuarios { get; set; } = [];
        public string? Busqueda { get; set; }
        public int? TipoSeleccionado { get; set; }
        public bool? ActivoSeleccionado { get; set; }
        public int TotalRegistros { get; set; }
        public int PaginaActual { get; set; } = 1;
        public int RegistrosPorPagina { get; set; } = 10;
        public int TotalPaginas { get; set; }
    }
}
