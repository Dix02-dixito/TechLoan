namespace TechLoan.Api.Models
{
    public class CatalogoEquipoDto
    {
        public int IdModelo { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Marca { get; set; } = string.Empty;
        public string? FotoUrl { get; set; }
        public string? Accesorios { get; set; }
        public string Categoria { get; set; } = string.Empty;
        public int UnidadesDisponibles { get; set; }
    }
}