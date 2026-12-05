namespace TechLoan.Web.Models
{
    public class Cuenta
    {
        public int IdCuenta { get; set; }
        public int IdPersona { get; set; }
        public RolUsuario Rol { get; set; }
        public bool Activa { get; set; }
        public string ContrasenaHash { get; set; } = string.Empty;
        public bool DebeCambiarContrasena { get; set; }
        public DateTime FechaCreacion { get; set; }
    }
}
