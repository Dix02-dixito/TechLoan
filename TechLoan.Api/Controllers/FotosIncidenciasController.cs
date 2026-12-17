using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechLoan.Api.Models;

namespace TechLoan.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Encargado,Administrador")]
public class FotosIncidenciasController(  IWebHostEnvironment entorno) : ControllerBase
{
    [HttpPost]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(6 * 1024 * 1024)] 
    public async Task<IActionResult> SubirFoto(
    [FromForm] FotoIncidenciaDto modelo)
    {
        if (modelo.Foto == null || modelo.Foto.Length == 0)
        {
            return BadRequest(new
            {
                mensaje = "selecciona una fotografia"
            });
        }

        if (modelo.Foto.Length > 5 * 1024 * 1024) //limite maximo del archivo osea 5mb
        {
            return BadRequest(new
            {
                mensaje = "maximo de 5mb"
            });
        }

        var extension = Path.GetExtension(modelo.Foto.FileName).ToLowerInvariant();

        string[] extensionesPermitidas =
        {
            ".jpg", ".jpeg", ".png"
        };

        if (!extensionesPermitidas.Contains(extension))
        {
            return BadRequest(new
            {
                mensaje = "solo se permite jpg jpeg o png"
            });
        }

        if (!await EsImagenValidaAsync(modelo.Foto, extension))
        {
            return BadRequest(new
            {
                mensaje = "el archivo es incorrecta"
            });
        }

        var carpeta = Path.Combine( entorno.ContentRootPath,"Archivos","Incidencias");

        Directory.CreateDirectory(carpeta);

        var nombreArchivo = Guid.NewGuid().ToString("N") + extension;

        var rutaCompleta = Path.Combine( carpeta,nombreArchivo);

        using (var archivo = new FileStream(rutaCompleta,FileMode.CreateNew))
        {
            await modelo.Foto.CopyToAsync(archivo);
        }

        var fotoUrl = $"api/FotosIncidencias/{nombreArchivo}";

        return Ok(new
        {
            mensaje = "Fotografía guardada correctamente.", fotoUrl
        });
    }

    private static async Task<bool> EsImagenValidaAsync(IFormFile foto,string extension)
    {
        byte[] cabecera = new byte[8];

        using var contenido = foto.OpenReadStream();

        int leidos = await contenido.ReadAtLeastAsync(cabecera, 8, throwOnEndOfStream: false);

        if (leidos < 8) return false;

        if (extension == ".png")
        {
            byte[] firmaPng =
            {
                137, 80, 78, 71, 13, 10, 26, 10
            };

            return cabecera.SequenceEqual(firmaPng);
        }
        //para validar las fotografias jpg y jpeg
        return cabecera[0] == 255 && cabecera[1] == 216 && cabecera[2] == 255;
    }

    [HttpGet("{nombreArchivo}")]
    public IActionResult ObtenerFoto(string nombreArchivo)
    {
        var extension = Path.GetExtension( nombreArchivo).ToLowerInvariant();

        if (extension != ".jpg" && extension != ".jpeg" && extension != ".png")
        {
            return BadRequest(new
            {
                mensaje = "formato de fotografia invalido"
            });
        }

        var nombreSinExtension =Path.GetFileNameWithoutExtension(nombreArchivo);

        if (Path.GetFileName(nombreArchivo) != nombreArchivo ||!Guid.TryParseExact(nombreSinExtension, "N", out _))
        {
            return BadRequest(new
            {
                mensaje = "la extension de la foto es invalida"
            });
        }

        var rutaCompleta = Path.Combine(entorno.ContentRootPath, "Archivos","Incidencias", nombreArchivo );

        if (!System.IO.File.Exists(rutaCompleta))
        {
            return NotFound(new
            {
                mensaje = "La fotografía no existe."
            });
        }

        var tipoContenido = extension == ".png"? "image/png" : "image/jpeg";

        Response.Headers["X-Content-Type-Options"] = "nosniff";
        Response.Headers["Cache-Control"] = "private, no-store";

        return PhysicalFile(rutaCompleta, tipoContenido);
    }
}