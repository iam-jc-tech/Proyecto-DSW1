using System.ComponentModel.DataAnnotations;

namespace Proyecto_dsw1.DTOs
{
    public class RecuperarClaveDto
    {
        [Required(ErrorMessage = "Ingrese su correo electrónico")]
        [EmailAddress(ErrorMessage = "Correo electrónico inválido")]
        [StringLength(254)]
        [Display(Name = "Correo electrónico")]
        public string correo { get; set; } = string.Empty;
    }
}