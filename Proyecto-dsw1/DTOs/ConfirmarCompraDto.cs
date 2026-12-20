using System.ComponentModel.DataAnnotations;

namespace Proyecto_dsw1.DTOs
{
    public class ConfirmarCompraDto
    {
        [Required]
        [StringLength(120)]
        public string direccion { get; set; } = "";

        [Required]
        [StringLength(50)]
        public string ciudad { get; set; } = "";

        [StringLength(100)]
        public string referencia { get; set; } = "";

        [Required]
        [RegularExpression(@"^9[0-9]{8}$")]
        public string telefono { get; set; } = "";

        [Required]
        public string metodoPago { get; set; } = "";

        public bool aceptaTerminos { get; set; }

        [Required]
        [MinLength(1)]
        public List<ArticuloCompraDto> productos { get; set; }
            = new List<ArticuloCompraDto>();
    }

    public class ArticuloCompraDto
    {
        [Range(1, int.MaxValue)]
        public int id { get; set; }

        [Range(1, 100)]
        public int cantidad { get; set; }
    }
}