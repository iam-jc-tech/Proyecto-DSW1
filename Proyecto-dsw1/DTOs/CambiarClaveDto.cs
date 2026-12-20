using System.ComponentModel.DataAnnotations;

namespace Proyecto_dsw1.DTOs
{
    public class CambiarClaveDto
    {
        [Required(ErrorMessage = "Ingrese su contraseña actual")]
        [DataType(DataType.Password)]
        public string claveActual { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese la nueva contraseña")]
        [StringLength(128, MinimumLength = 12,
            ErrorMessage = "La contraseña debe tener al menos 12 caracteres")]
        [DataType(DataType.Password)]
        public string nuevaClave { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirme la nueva contraseña")]
        [Compare(nameof(nuevaClave),
            ErrorMessage = "Las contraseñas no coinciden")]
        [DataType(DataType.Password)]
        public string confirmarClave { get; set; } = string.Empty;
    }
}