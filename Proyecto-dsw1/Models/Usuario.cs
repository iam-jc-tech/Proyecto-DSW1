using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Proyecto_dsw1.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(50, MinimumLength = 2,
            ErrorMessage = "El nombre debe tener entre 2 y 50 caracteres")]
        [Display(Name = "Nombres")]
        public string nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Los apellidos son obligatorios")]
        [StringLength(80, MinimumLength = 2,
            ErrorMessage = "Los apellidos deben tener entre 2 y 80 caracteres")]
        [Display(Name = "Apellidos")]
        public string apellidos { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo es obligatorio")]
        [StringLength(254)]
        [EmailAddress(ErrorMessage = "Ingrese un correo electrónico válido")]
        [Display(Name = "Correo electrónico")]
        public string correo { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        [DataType(DataType.Password)]
        [JsonIgnore]
        public string clave { get; set; } = string.Empty;

        [Required(ErrorMessage = "El DNI es obligatorio")]
        [StringLength(8, MinimumLength = 8)]
        [RegularExpression(@"^[0-9]{8}$",
            ErrorMessage = "El DNI debe contener exactamente 8 dígitos")]
        [Display(Name = "DNI")]
        public string documentoIdentidad { get; set; } = string.Empty;

        [Required(ErrorMessage = "El celular es obligatorio")]
        [StringLength(9)]
        [RegularExpression(@"^9[0-9]{8}$",
            ErrorMessage = "El celular debe tener 9 dígitos y comenzar por 9")]
        [Display(Name = "Celular")]
        public string celular { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha de nacimiento es obligatoria")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de nacimiento")]
        public DateTime fechaNacimiento { get; set; }

        [Display(Name = "Cuenta activa")]
        public bool activo { get; set; } = true;

        [Display(Name = "Correo verificado")]
        public bool correoVerificado { get; set; } = false;

        [Display(Name = "Último acceso")]
        public DateTime? ultimoAcceso { get; set; }

        [Required]
        [Display(Name = "Rol del usuario")]
        public int RolId { get; set; }

        [ForeignKey(nameof(RolId))]
        public Rol? Rol { get; set; }

        [Display(Name = "Fecha de registro")]
        public DateTime fechaRegistro { get; set; } = DateTime.UtcNow;
    }
}