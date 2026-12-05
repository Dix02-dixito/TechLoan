namespace TechLoan.Web.Models
{
    public class Prestamo
    {
        public int IdPrestamo { get; set; }
        public int IdSolicitud { get; set; }
        public DateTime FechaEntregaReal { get; set; }
        public string CondicionEntrega { get; set; } = string.Empty;
        public string? AccesoriosEntrega { get; set; }
        public string? FotoEntregaUrl { get; set; }
        public int IdEntregadoPor { get; set; }
        public DateTime? FechaDevolucionReal { get; set; }
        public string? CondicionDevolucion { get; set; }
        public string? AccesoriosDevolucion { get; set; }
        public int? IdRecibidoPor { get; set; }
    }
}
