using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechLoan.Api.Datos.Interfaces;
using TechLoan.Api.Models;

namespace TechLoan.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Administrador")]
public class SancionesController(ISancionDatos sancionDatos) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> RegistrarSancion ([FromBody] SancionRegistroDto modelo)
    {
        if(!int.TryParse(User.FindFirst("IdCuenta")?.Value,
            out int idAdministrador))
        {
            return Unauthorized();

        }

        if (modelo.Tipo == 2 && (!modelo.Dias.HasValue || modelo.Dias.Value <= 0))
        {
            return BadRequest(new
            {
                Mensaje = "la restriccion requiere que pongas una cantidad de dias mayor a 0"

            });
        }
        if (modelo.Tipo == 1)
        {
            modelo.Dias = null;

        }

        var idSancion = await sancionDatos.RegistrarSancionAsync(modelo, idAdministrador);

        return StatusCode(StatusCodes.Status201Created, new SancionRegistroRespuestaDto
        {
            IdSancion = idSancion,
            Mensaje = "La sancion se registro correctamente"
        });

    }

    [HttpGet]
    public async Task<IActionResult> ListarSanciones(
    [FromQuery] string? busqueda,
    [FromQuery] byte? estado,
    [FromQuery] int pagina = 1,
    [FromQuery] int registrosPorPagina = 10)
    { 
     if (pagina < 1)
        {
            return BadRequest(new { 
             mensaje = "la pagina debe ser mayor a 0"
             });
        }
     if (registrosPorPagina < 1 || registrosPorPagina > 50 )
        {
            return BadRequest(new
            {
                mensaje = " la cantidad de registros debe estar entre 1 y 50"
            });

        }

     if (estado.HasValue && (estado.Value < 1 || estado.Value > 3 ))
        {
            return BadRequest(new
            {
                mensaje = " el estado debe ser 1 , 2 o 3"
            });
        }
     if(string.IsNullOrWhiteSpace(busqueda))
        {
            busqueda = null;
        }
     else
        {
            busqueda = busqueda.Trim();
            if(busqueda.Length > 100)
            {
                return BadRequest(new
                {
                    mensaje = "maximo de 100 caracteres en la busqueda"
                });

            }
        }
        var resultado = await sancionDatos.ListarSancionesAsync(
            busqueda, estado, pagina, registrosPorPagina);
        return Ok(resultado);
    
    }

    [HttpGet("{idSancion:int}")]
    public async Task<IActionResult> ObtenerSancion(
    int idSancion)
    {
        if (idSancion <= 0)
        {
            return BadRequest(new
            {
                mensaje = "el id de la sancion debe ser mayor a 0"
            });
        }

        var sancion = await sancionDatos.ObtenerSancionAsync(idSancion);

        if (sancion == null)
        {
            return NotFound(new
            {
                mensaje = "no se encontro la sancion"
            });
        }

        return Ok(sancion);
    }

    [HttpPut("{idSancion:int}/anular")]
    public async Task<IActionResult> AnularSancion(
    int idSancion,
    [FromBody] SancionAnulacionDto modelo)
    {
        if (idSancion <= 0)
        {
            return BadRequest(new
            {
                mensaje = "el id de la sancion debe ser mayor a 0"
            });
        }

        if (!int.TryParse(
            User.FindFirst("IdCuenta")?.Value, out int idAdministrador))
        {
            return Unauthorized();
        }

        await sancionDatos.AnularSancionAsync(idSancion,modelo,idAdministrador);

        return Ok(new
        {
            mensaje = "la sancion fue retirada correctamente"
        });
    }


}
