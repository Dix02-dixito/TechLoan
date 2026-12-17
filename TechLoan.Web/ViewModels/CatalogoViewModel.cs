using TechLoan.Web.DTOs;

namespace TechLoan.Web.ViewModels
{
    public class CatalogoViewModel
    {
        public CatalogoPaginadoDto Catalogo { get; set; } = new();

        public string? Busqueda { get; set; }
        public int? IdCategoria { get; set; }
        public DateTime? Recojo { get; set; }
        public DateTime? Limite { get; set; }

        public string? Mensaje { get; set; }
    }
}