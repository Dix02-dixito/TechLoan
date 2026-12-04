using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using TechLoan.Api.Models;

namespace TechLoan.Api.Servicios;

public interface ITokenService
{
    (string Token, DateTime ExpiraEn) GenerarToken(CuentaLogin cuenta);
}

public class TokenService : ITokenService
{
    private readonly IConfiguration _config;

    public TokenService(IConfiguration config)
    {
        _config = config;
    }

    public (string Token, DateTime ExpiraEn) GenerarToken(CuentaLogin cuenta)
    {
        var clave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var credenciales = new SigningCredentials(clave, SecurityAlgorithms.HmacSha256);
        var expira = DateTime.UtcNow.AddHours(int.Parse(_config["Jwt:Horas"] ?? "8"));

        var claims = new List<Claim>
        {
            new Claim("IdCuenta", cuenta.IdCuenta.ToString()),
            new Claim("IdPersona", cuenta.IdPersona.ToString()),
            new Claim(ClaimTypes.Role, cuenta.Rol.ToString()),
            new Claim(ClaimTypes.Name, $"{cuenta.Nombres} {cuenta.Apellidos}")
        };

        var jwt = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: expira,
            signingCredentials: credenciales);

        return (new JwtSecurityTokenHandler().WriteToken(jwt), expira);
    }
}