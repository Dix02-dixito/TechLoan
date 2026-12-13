using System.ComponentModel.DataAnnotations;

namespace TechLoan.Api.Models
{
    public class RegistrarSolicitudDto
    {
        [Required]
        public int IdModelo { get; set; }

        [Required]
        [StringLength(300, MinimumLength = 5)]
        public string Motivo { get; set; } = string.Empty;

        [Required]
        public DateTime RecojoProgramado { get; set; }

        [Required]
        public DateTime DevolucionLimite { get; set; }
    }
}