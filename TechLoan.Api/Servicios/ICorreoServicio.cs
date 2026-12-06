namespace TechLoan.Api.Servicios
{
    public interface ICorreoServicio
    {
        Task EnviarCodigoAsync(string destino, string codigo);
    }
}
