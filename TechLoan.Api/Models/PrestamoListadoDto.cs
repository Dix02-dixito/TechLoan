namespace TechLoan.Api.Models
{
    public class PrestamoListadoDto
    {
        public int IdPrestamo { get; set; }
        public int IdSolicitud { get; set; }
        public string CodigoSolicitud { get; set; } = string.Empty;

        public string Modelo { get; set; } = string.Empty;
        public string Marca { get; set; } = string.Empty;
        public string? CodigoInventario { get; set; }

        public DateTime FechaEntregaReal { get; set; }
        public DateTime DevolucionLimite { get; set; }
        public DateTime? FechaDevolucionReal { get; set; }

        public string CondicionEntrega { get; set; } = string.Empty;
        public string? CondicionDevolucion { get; set; }

        public string EstadoPrestamo { get; set; } = string.Empty;
        public bool EstaVencido { get; set; }
    }
}
