using TechLoan.Api.Models;

namespace TechLoan.Api.Servicios
{
    public interface ITokenService
    {
        
            (string Token, DateTime ExpiraEn) GenerarToken(CuentaLoginDto cuenta);
        
    }
}
