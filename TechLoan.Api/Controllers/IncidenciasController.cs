using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechLoan.Api.Datos.Implementaciones;
using TechLoan.Api.Datos.Interfaces;

namespace TechLoan.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Administrador")]
public class IncidenciasController (IIncidenciaDatos incidenciaDatos) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult>  ListadIncidencias(
        int pagina = 1,
        int registrosPorPagina = 10)
    {
        if (pagina < 1 || registrosPorPagina < 1 || registrosPorPagina > 50)
        {
            return BadRequest(new
            {
                mensaje = "La pagina consultada debe ser entre 1 a 50"
            });
        
        }
        var lista = await incidenciaDatos.ListarIncidenciasAsync(pagina, registrosPorPagina);
        return Ok(lista);

    }

    [HttpGet("{idIncidencia:int}")]
    public async Task<IActionResult> ObtenerIncidencia(int idIncidencia)
    {
        if (idIncidencia <= 0)
        {
            return BadRequest(new
            {
                mensaje = "el id debe ser un valor mayor a 0"
            });
        }
        var detalle = await incidenciaDatos.ObtenerIncidenciaAsync(idIncidencia);

        if (detalle == null)
        {
            return NotFound(new
            {
                mensaje = "no se encontro la incidencia"
            });
        }
        return Ok(detalle);
    }

    [HttpPut("{idIncidencia:int}/revisar")]
    public async Task<IActionResult> MarcarIncidenciaRevisada(int idIncidencia)
    {
        if (idIncidencia <= 0)
        {
            return BadRequest(new

            {
                mensaje = "el id debe ser un valor mayor a 0 "
            });
        }

        if (!int.TryParse(
            User.FindFirst("IdCuenta")?.Value,
            out int idAdministrador))
        {
            return Unauthorized();
         
        }

        await incidenciaDatos.MarcarIncidenciaRevisadaAsync(idIncidencia, idAdministrador);
        return Ok(new
        {
            mensaje = "la incidencia fue revisada correctamente"
        });

    }

    [HttpGet("paginadas")]
    public async Task<IActionResult> ListarDevolucionesPaginadas(
    [FromQuery] string? busqueda,
    [FromQuery] byte? estado,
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

        if (estado.HasValue &&
        (estado.Value < 1 || estado.Value > 2))
        {
            return BadRequest(new
            {
                mensaje = "El estado debe ser 1 o 2."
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
                    mensaje = "La búsqueda admite hasta 100 caracteres."
                });
            }
        }


        var resultado = await incidenciaDatos.ListarIncidenciasPaginadasAsync(busqueda, estado, pagina, registrosPorPagina);

        return Ok(resultado);
    }

}
