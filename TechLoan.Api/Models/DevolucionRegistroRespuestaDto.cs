namespace TechLoan.Api.Models;

//Devuelve el resultado de la operacion de registro de la devolucion//
public class DevolucionRegistroRespuestaDto
{

    public int IdPrestamo { get; set; }
    public int MinutosAtraso { get; set; }
    public int IncidenciasRegistradas { get; set; }

}
