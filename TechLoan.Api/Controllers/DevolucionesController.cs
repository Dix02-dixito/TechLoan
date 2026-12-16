using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using TechLoan.Api.Datos.Interfaces;
using TechLoan.Api.Models;




namespace TechLoan.Api.Controllers;


[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Encargado,Administrador")]
public class DevolucionesController (IDevolucionDatos devolucionDatos) : ControllerBase 
{
    [HttpGet]
    public async Task<IActionResult> ListarDevoluciones(
    [FromQuery] string? busqueda,
    [FromQuery] bool soloVencidos = false,
    [FromQuery] int pagina = 1,
    [FromQuery] int registrosPorPagina = 10)
    {
        if (pagina < 1 ||registrosPorPagina < 1 ||registrosPorPagina > 50)
        {
            return BadRequest(new
            {
                mensaje = "ingresa un valor entre 1 a 50"
            });
        }

        if (string.IsNullOrWhiteSpace(busqueda))
        {
            busqueda = null;
        }
        else
        {
            busqueda = busqueda.Trim();

            if (busqueda.Length > 100)
            {
                return BadRequest(new
                {
                    mensaje = "maximo de 100 caracterez"
                });
            }
        }

        var lista = await devolucionDatos.ListarDevolucionesAsync( busqueda, soloVencidos, pagina, registrosPorPagina );

        return Ok(lista);
    }

    [HttpGet("paginadas")]
    public async Task<IActionResult> ListarDevolucionesPaginadas(
     [FromQuery] string? busqueda,
    [FromQuery] bool soloVencidos = false,
    [FromQuery] int pagina = 1,
    [FromQuery] int registrosPorPagina = 10)
    {
        if (pagina < 1 || registrosPorPagina < 1 || registrosPorPagina > 50)
        {
            return BadRequest(new
            {
                mensaje = "ingresa un valor entre 1 a 50"
            });
        }

        if (string.IsNullOrWhiteSpace(busqueda))
        {
            busqueda = null;
        }
        else
        {
            busqueda = busqueda.Trim();

            if (busqueda.Length > 100)
            {
                return BadRequest(new 
                {
                    mensaje = "maximo de 100 caracterez"
                });
            }
        }

        var resultado = await devolucionDatos.ListarDevolucionesPaginadasAsync(busqueda, soloVencidos, pagina, registrosPorPagina);

        return Ok(resultado);
    }


    [HttpGet("{idSolicitud:int}")]
    public async Task<IActionResult> ObtenerEntrega(int idSolicitud)
    {
        var entrega = await devolucionDatos.ObtenerEntregaAsync(idSolicitud);

        if (entrega == null)
        {
            return NotFound(new 
            { 
                mensaje = "No se encontro la entrega solicitada"
               });
        }
        return Ok(entrega);
    
    }

    [HttpPost("{idSolicitud:int}/confirmar")]
    public async Task<IActionResult> ConfirmarDevolucion(int idSolicitud, [FromBody] DevolucionRegistroDto modelo)
    {
        if (idSolicitud <= 0) 
        {
            return BadRequest(new { 
             mensaje = "la solicitud debe tener un id mayor a 0"
            });
        
        }
        if (!int.TryParse(
             User.FindFirst("IdCuenta")?.Value,
             out int idEncargado))
        {
            return Unauthorized();
        
        }

        if (modelo.DanoAfectaFuncionamiento && !modelo.DanoNuevo)
          {
           return BadRequest(new
           {
               mensaje = "indica si hay daño nuevo y si afecta al funcionamiento de el producto "
           });
          }

        var resultado = await devolucionDatos.ConfirmarDevolucionAsync(idSolicitud, idEncargado, modelo);

        return Ok(resultado);

          } 


    }
        


