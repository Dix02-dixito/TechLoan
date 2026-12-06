namespace TechLoan.Api.Models
{
    public class CuentaLoginDto
    {
       
            public int IdCuenta { get; set; }
            public int IdPersona { get; set; }
            public RolUsuario Rol { get; set; }
            public string ContrasenaHash { get; set; } = string.Empty;
            public bool DebeCambiarContrasena { get; set; }
            public string Nombres { get; set; } = string.Empty;
            public string Apellidos { get; set; } = string.Empty;
        
    }
}
