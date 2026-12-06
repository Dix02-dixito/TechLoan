namespace TechLoan.Api.Servicios
{
    public interface ICodigoServicio
    {
        string GenerarCodigo();
        string CalcularHash(int idPersona, string codigo);
    }
}
