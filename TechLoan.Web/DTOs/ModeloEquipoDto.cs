using System.ComponentModel.DataAnnotations;

namespace TechLoan.Web.DTOs
{
    public class ModeloEquipoDto
    {
        public int IdModelo { get; set; }
        public int IdCategoria { get; set; }

        public string Nombre { get; set; } = string.Empty;
        public string Marca { get; set; } = string.Empty;

        public string? FotoUrl { get; set; }
        public string? Accesorios { get; set; }
        public string? Categoria { get; set; }

        public bool Activo { get; set; }
        [Range(0, int.MaxValue, ErrorMessage = "Ingresa una cantidad de unidades igual o mayor que cero.")]
        [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired]
        public int Unidades { get; set; }
        public int? UnidadesOriginales { get; set; }
    }
}