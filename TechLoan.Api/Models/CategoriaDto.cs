namespace TechLoan.Api.Models
{
    public class CategoriaDto
    {
        public int IdCategoria { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public bool Activa { get; set; }
    }
}
