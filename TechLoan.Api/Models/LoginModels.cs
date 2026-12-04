namespace TechLoan.Api.Models
{
    public class LoginModels
    {
    }

    public class LoginRequest
    {
        public string Correo { get; set; } = string.Empty;
        public string Contrasena { get; set; } = string.Empty;
    }

    public class CuentaLogin
    {
        public int IdCuenta { get; set; }
        public int IdPersona { get; set; }
        public RolUsuario Rol { get; set; }
        public string ContrasenaHash { get; set; } = string.Empty;
        public bool DebeCambiarContrasena { get; set; }
        public string Nombres { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
    }

    public class LoginResponse
    {
        public string Token { get; set; } = string.Empty;
        public DateTime ExpiraEn { get; set; }
        public int IdCuenta { get; set; }
        public int IdPersona { get; set; }
        public string Rol { get; set; } = string.Empty;
        public string NombreCompleto { get; set; } = string.Empty;
        public bool DebeCambiarContrasena { get; set; }
    }
}
