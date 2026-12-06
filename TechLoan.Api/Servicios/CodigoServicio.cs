using System.Security.Cryptography;
using System.Text;

namespace TechLoan.Api.Servicios
{
    public class CodigoServicio : ICodigoServicio
    {
        // Código numérico de 6 dígitos
        public string GenerarCodigo() => RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");

        // SHA-256 determinista (la base de datos lo compara por igualdad), con el IdPersona 
        public string CalcularHash(int idPersona, string codigo)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes($"{idPersona}:{codigo}"));
            return Convert.ToHexString(bytes);
        }
    }
}
