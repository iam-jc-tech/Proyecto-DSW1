using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Proyecto_dsw1.Data;

namespace Proyecto_dsw1.Services
{
    /// <summary>
    /// Reglas del chat en vivo (las usan el Hub de SignalR y el ChatController):
    ///  - Tipos válidos: "Producto" y "Pedido".
    ///  - El cliente solo puede chatear en SUS conversaciones y sobre SUS pedidos.
    ///  - El administrador puede entrar a cualquier conversación.
    /// </summary>
    public class ChatService
    {
        public const string Producto = "Producto";
        public const string Pedido = "Pedido";

        private readonly AppDbContext _context;

        public ChatService(AppDbContext context)
        {
            _context = context;
        }

        public static string? NormalizarTipo(string? tipo)
        {
            if (string.Equals(tipo, Producto, StringComparison.OrdinalIgnoreCase)) return Producto;
            if (string.Equals(tipo, Pedido, StringComparison.OrdinalIgnoreCase)) return Pedido;
            return null;
        }

        // Nombre del grupo de SignalR de una conversación
        public static string Grupo(int clienteId, string tipo, int referenciaId)
            => $"chat-{clienteId}-{tipo}-{referenciaId}";

        public const string GrupoAdministradores = "chat-administradores";

        public static int? UsuarioId(ClaimsPrincipal user)
            => int.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out int id) ? id : null;

        public static bool EsAdmin(ClaimsPrincipal user) => user.IsInRole("Administrador");

        /// <summary>
        /// Valida el acceso y devuelve el clienteId real de la conversación
        /// (o null si no tiene permiso).
        /// </summary>
        public async Task<int?> ResolverClienteAsync(
            ClaimsPrincipal user, string tipo, int referenciaId, int clienteIdSolicitado)
        {
            int? usuarioId = UsuarioId(user);
            if (usuarioId == null || referenciaId <= 0) return null;

            if (EsAdmin(user))
            {
                // El administrador abre la conversación de un cliente concreto.
                // Para un pedido, el cliente es el dueño del pedido.
                if (tipo == Pedido)
                {
                    var duenio = await _context.Pedido
                        .Where(p => p.Id == referenciaId)
                        .Select(p => (int?)p.usuarioId)
                        .FirstOrDefaultAsync();
                    return duenio;
                }

                bool existeProducto = await _context.Producto.AnyAsync(p => p.Id == referenciaId);
                bool existeCliente = await _context.Usuarios.AnyAsync(u => u.Id == clienteIdSolicitado);
                return existeProducto && existeCliente ? clienteIdSolicitado : null;
            }

            if (!user.IsInRole("Cliente")) return null;

            // Cliente: siempre su propio Id
            if (tipo == Pedido)
            {
                bool esSuyo = await _context.Pedido
                    .AnyAsync(p => p.Id == referenciaId && p.usuarioId == usuarioId);
                return esSuyo ? usuarioId : null;
            }

            bool existe = await _context.Producto.AnyAsync(p => p.Id == referenciaId);
            return existe ? usuarioId : null;
        }

        // Título de la conversación (nombre del producto o número de pedido)
        public async Task<string> TituloAsync(string tipo, int referenciaId)
        {
            if (tipo == Pedido)
            {
                var numero = await _context.Pedido
                    .Where(p => p.Id == referenciaId)
                    .Select(p => p.numeroPedido)
                    .FirstOrDefaultAsync();
                return "Pedido " + (numero ?? referenciaId.ToString());
            }

            var nombre = await _context.Producto
                .Where(p => p.Id == referenciaId)
                .Select(p => p.nombre)
                .FirstOrDefaultAsync();
            return nombre ?? "Producto";
        }
    }
}
