using System.ComponentModel.DataAnnotations;

namespace TechLoan.Api.Models;

public class FotoIncidenciaDto
{
    [Required(ErrorMessage = "selecciona una fotografia valida")]
    public IFormFile? Foto { get; set; }
}