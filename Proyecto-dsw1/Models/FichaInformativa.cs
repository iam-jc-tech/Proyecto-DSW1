using System.ComponentModel.DataAnnotations;

namespace Proyecto_dsw1.Models
{
    public class FichaInformativa
    {
        public int Id { get; set; }

        [Required]
        [StringLength(20)]
        public string Codigo { get; set; } = "";

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = "";

        [Required]
        [StringLength(500)]
        public string Descripcion { get; set; } = "";

        [Required]
        [StringLength(30)]
        public string Tipo { get; set; } = "";

        [StringLength(250)]
        public string ImagenUrl { get; set; } = "";

        public bool RequiereAutorizacion { get; set; } = true;

        public bool Activo { get; set; } = true;
    }
}