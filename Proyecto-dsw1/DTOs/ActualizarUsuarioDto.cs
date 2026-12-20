using System.ComponentModel.DataAnnotations;

namespace Proyecto_dsw1.DTOs
{
    public class ActualizarUsuarioDto : IValidatableObject
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Los nombres son obligatorios")]
        [StringLength(50, MinimumLength = 2)]
        [Display(Name = "Nombres")]
        public string nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Los apellidos son obligatorios")]
        [StringLength(80, MinimumLength = 2)]
        [Display(Name = "Apellidos")]
        public string apellidos { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(ErrorMessage = "Correo electrónico inválido")]
        [StringLength(254)]
        [Display(Name = "Correo electrónico")]
        public string correo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El DNI es obligatorio")]
        [RegularExpression(@"^[0-9]{8}$",
            ErrorMessage = "El DNI debe tener 8 dígitos")]
        [Display(Name = "DNI")]
        public string documentoIdentidad { get; set; } = string.Empty;

        [Required(ErrorMessage = "El celular es obligatorio")]
        [RegularExpression(@"^9[0-9]{8}$",
            ErrorMessage = "Ingrese un celular válido")]
        [Display(Name = "Celular")]
        public string celular { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de nacimiento")]
        public DateTime fechaNacimiento { get; set; }

        [Range(1, 2, ErrorMessage = "Seleccione un rol válido")]
        [Display(Name = "Rol")]
        public int RolId { get; set; }

        [Display(Name = "Cuenta activa")]
        public bool activo { get; set; } = true;

        [StringLength(128, MinimumLength = 12,
            ErrorMessage = "La contraseña debe tener entre 12 y 128 caracteres")]
        [DataType(DataType.Password)]
        [Display(Name = "Nueva contraseña")]
        public string? clave { get; set; }

        public IEnumerable<ValidationResult> Validate(
            ValidationContext validationContext)
        {
            if (fechaNacimiento == default ||
                fechaNacimiento.Date > DateTime.Today)
            {
                yield return new ValidationResult(
                    "Ingrese una fecha de nacimiento válida",
                    new[] { nameof(fechaNacimiento) });
            }
        }
    }
}