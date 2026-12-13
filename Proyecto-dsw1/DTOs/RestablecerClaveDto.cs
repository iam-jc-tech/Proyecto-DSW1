using System.ComponentModel.DataAnnotations;

namespace Proyecto_dsw1.DTOs
{
    public class RestablecerClaveDto
    {
        [Required]
        [EmailAddress]
        [StringLength(254)]
        public string correo { get; set; } = string.Empty;

        [Required]
        public string token { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese la nueva contraseña")]
        [StringLength(128, MinimumLength = 12,
            ErrorMessage = "Ingrese entre 12 y 128 caracteres")]
        [DataType(DataType.Password)]
        [Display(Name = "Nueva contraseña")]
        public string nuevaClave { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirme su contraseña")]
        [Compare(nameof(nuevaClave),
            ErrorMessage = "Las contraseñas no coinciden")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirmar contraseña")]
        public string confirmarClave { get; set; } = string.Empty;
    }
}