namespace TechLoan.Web.DTOs
{
    public class ModeloEquipoDto
    {
        public int IdModelo { get; set; }
        public int IdCategoria { get; set; }

        public string Nombre { get; set; } = string.Empty;
        public string Marca { get; set; } = string.Empty;

        public string? FotoUrl { get; set; }
        public string? Accesorios { get; set; }
        public string? Categoria { get; set; }

        public bool Activo { get; set; }
        public int Unidades { get; set; }
    }
}
