using System.ComponentModel.DataAnnotations;

namespace Proyecto_dsw1.DTOs
{
    public class ActualizarPerfilDto
    {
        [Required(ErrorMessage = "Ingrese sus nombres")]
        [StringLength(50, MinimumLength = 2)]
        [Display(Name = "Nombres")]
        public string nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese sus apellidos")]
        [StringLength(80, MinimumLength = 2)]
        [Display(Name = "Apellidos")]
        public string apellidos { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese su celular")]
        [RegularExpression(@"^9[0-9]{8}$",
            ErrorMessage = "Ingrese un celular válido")]
        [Display(Name = "Celular")]
        public string celular { get; set; } = string.Empty;
    }
}