using System.ComponentModel.DataAnnotations;

namespace Proyecto_dsw1.DTOs
{
    public class RegistrarUsuarioDto : IValidatableObject
    {
        [Required(ErrorMessage = "Los nombres son obligatorios.")]
        [StringLength(50, MinimumLength = 2)]
        [Display(Name = "Nombres")]
        public string nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Los apellidos son obligatorios.")]
        [StringLength(80, MinimumLength = 2)]
        [Display(Name = "Apellidos")]
        public string apellidos { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "Ingresa un correo válido.")]
        [StringLength(254)]
        [Display(Name = "Correo electrónico")]
        public string correo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El DNI es obligatorio.")]
        [RegularExpression(@"^[0-9]{8}$",
            ErrorMessage = "El DNI debe tener exactamente 8 dígitos.")]
        [Display(Name = "DNI")]
        public string documentoIdentidad { get; set; } = string.Empty;

        [Required(ErrorMessage = "El celular es obligatorio.")]
        [RegularExpression(@"^9[0-9]{8}$",
            ErrorMessage = "El celular debe tener 9 dígitos y comenzar con 9.")]
        [Display(Name = "Celular")]
        public string celular { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha de nacimiento es obligatoria.")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de nacimiento")]
        public DateTime fechaNacimiento { get; set; }

        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        [StringLength(128, MinimumLength = 12,
            ErrorMessage = "La contraseña debe tener entre 12 y 128 caracteres.")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string clave { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirma tu contraseña.")]
        [Compare(nameof(clave),
            ErrorMessage = "Las contraseñas no coinciden.")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirmar contraseña")]
        public string confirmarClave { get; set; } = string.Empty;

        public bool aceptaTerminos { get; set; }

        // Rol del usuario (1 = Administrador, 2 = Cliente).
        // El registro público (/Home/Registro) siempre usa Cliente;
        // desde el panel (/Usuarios/Create) el administrador lo elige.
        [Range(1, 2, ErrorMessage = "Seleccione un rol válido.")]
        [Display(Name = "Rol del usuario")]
        public int RolId { get; set; } = 2;

        public IEnumerable<ValidationResult> Validate(
            ValidationContext validationContext)
        {
            DateTime hoy = DateTime.Today;

            if (fechaNacimiento == default)
            {
                yield return new ValidationResult(
                    "Ingresa tu fecha de nacimiento.",
                    new[] { nameof(fechaNacimiento) });
            }
            else if (fechaNacimiento.Date > hoy)
            {
                yield return new ValidationResult(
                    "La fecha de nacimiento no puede ser futura.",
                    new[] { nameof(fechaNacimiento) });
            }
            else
            {
                int edad = hoy.Year - fechaNacimiento.Year;

                if (fechaNacimiento.Date > hoy.AddYears(-edad))
                {
                    edad--;
                }

                if (edad < 18)
                {
                    yield return new ValidationResult(
                        "Debes tener al menos 18 años para registrarte.",
                        new[] { nameof(fechaNacimiento) });
                }

                if (edad > 100)
                {
                    yield return new ValidationResult(
                        "Ingresa una fecha de nacimiento válida. La edad máxima es de 100 años.",
                        new[] { nameof(fechaNacimiento) });
                }
            }

            if (!aceptaTerminos)
            {
                yield return new ValidationResult(
                    "Debes aceptar los términos y condiciones.",
                    new[] { nameof(aceptaTerminos) });
            }
        }
    }
}