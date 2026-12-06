namespace TechLoan.Api.Models
{
    public class LoginRespuestaDto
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
