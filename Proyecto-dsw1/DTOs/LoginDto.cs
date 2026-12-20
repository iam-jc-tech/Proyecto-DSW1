using System.ComponentModel.DataAnnotations;

namespace Proyecto_dsw1.DTOs
{
    public class LoginDto
    {
        [Required(ErrorMessage = "Ingrese su correo electrónico")]
        [EmailAddress(ErrorMessage = "Correo electrónico inválido")]
        [StringLength(254)]
        [Display(Name = "Correo electrónico")]
        public string correo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese su contraseña")]
        [StringLength(128)]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string clave { get; set; } = string.Empty;

        [Display(Name = "Recordar mi sesión")]
        public bool recordarSesion { get; set; }
    }
}