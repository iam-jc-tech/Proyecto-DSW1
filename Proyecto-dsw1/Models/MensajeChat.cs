using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Proyecto_dsw1.Models
{
    /// <summary>
    /// Mensaje del chat en vivo entre un cliente y el administrador.
    /// Cada conversación se identifica por: cliente + tipo (Producto o Pedido) + referenciaId
    /// (el Id del producto o del pedido del que se está hablando).
    /// </summary>
    public class MensajeChat
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Cliente")]
        public int clienteId { get; set; }

        [Required]
        [StringLength(20)]
        [Display(Name = "Tipo de conversación")]
        public string tipo { get; set; } = "Producto"; // Producto | Pedido

        [Required]
        [Display(Name = "Producto o pedido")]
        public int referenciaId { get; set; }

        [Required]
        [Display(Name = "Enviado por")]
        public int emisorId { get; set; }

        [Required]
        [StringLength(20)]
        [Display(Name = "Rol de quien envía")]
        public string emisorRol { get; set; } = "Cliente"; // Cliente | Administrador

        [Required]
        [StringLength(100)]
        [Display(Name = "Nombre de quien envía")]
        public string emisorNombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El mensaje es obligatorio")]
        [StringLength(500, ErrorMessage = "El mensaje no puede superar los 500 caracteres")]
        [Display(Name = "Mensaje")]
        public string texto { get; set; } = string.Empty;

        [Display(Name = "Fecha de envío")]
        public DateTime fechaEnvio { get; set; } = DateTime.Now;

        [Display(Name = "Leído")]
        public bool leido { get; set; }

        [ForeignKey(nameof(clienteId))]
        public Usuario? cliente { get; set; }
    }
}
