using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Proyecto_dsw1.Repositories;
using Proyecto_dsw1.Services;

namespace Proyecto_dsw1.Controllers
{
    /// <summary>
    /// CHAT EN VIVO cliente <-> administrador (sobre Productos y Pedidos).
    ///   Vistas:  /Chat/Conversacion?tipo=Producto&id=5   (cliente)
    ///            /Chat/MisChats                          (cliente)
    ///            /Chat/Index                             (administrador: bandeja)
    ///   API:     GET api/chat/conversaciones
    ///            GET api/chat/mensajes?tipo=Producto&referenciaId=5&clienteId=2
    ///   Tiempo real: Hubs/ChatHub.cs (SignalR, ruta /chatHub)
    /// </summary>
    [Authorize(Roles = "Administrador,Cliente")]
    public class ChatController : Controller
    {
        private readonly ChatRepository _chatRepository;
        private readonly ChatService _chatService;

        public ChatController(ChatRepository chatRepository, ChatService chatService)
        {
            _chatRepository = chatRepository;
            _chatService = chatService;
        }

        // =====================================================
        // VISTAS
        // =====================================================

        // Cliente: chat sobre un producto o uno de sus pedidos
        [HttpGet]
        [Authorize(Roles = "Cliente")]
        public async Task<IActionResult> Conversacion(string tipo, int id)
        {
            var tipoValido = ChatService.NormalizarTipo(tipo);
            if (tipoValido == null) return NotFound();

            var clienteId = await _chatService.ResolverClienteAsync(User, tipoValido, id, 0);
            if (clienteId == null) return NotFound();

            ViewBag.Tipo = tipoValido;
            ViewBag.ReferenciaId = id;
            ViewBag.ClienteId = clienteId.Value;
            ViewBag.Titulo = await _chatService.TituloAsync(tipoValido, id);

            return View();
        }

        // Cliente: lista de sus conversaciones
        [HttpGet]
        [Authorize(Roles = "Cliente")]
        public IActionResult MisChats()
        {
            return View();
        }

        // Administrador: bandeja de conversaciones + chat
        // (opcional: ?tipo=Pedido&id=5 abre directamente esa conversación)
        [HttpGet]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Index(string? tipo, int? id, int? clienteId)
        {
            var tipoValido = ChatService.NormalizarTipo(tipo);

            if (tipoValido != null && id > 0)
            {
                var cliente = await _chatService.ResolverClienteAsync(
                    User, tipoValido, id.Value, clienteId ?? 0);

                if (cliente != null)
                {
                    ViewBag.AbrirTipo = tipoValido;
                    ViewBag.AbrirId = id.Value;
                    ViewBag.AbrirClienteId = cliente.Value;
                    ViewBag.AbrirTitulo = await _chatService.TituloAsync(tipoValido, id.Value);
                }
            }

            return View();
        }

        // =====================================================
        // API REST (aparece en Swagger)
        // =====================================================

        // GET api/chat/conversaciones  (admin: todas | cliente: las suyas)
        [HttpGet("api/chat/conversaciones")]
        public async Task<IActionResult> Conversaciones()
        {
            bool esAdmin = ChatService.EsAdmin(User);
            int? clienteId = esAdmin ? null : ChatService.UsuarioId(User);

            var lista = await _chatRepository.ListarConversacionesSP(
                clienteId, esAdmin ? "Administrador" : "Cliente");

            return Ok(lista);
        }

        // GET api/chat/mensajes?tipo=Producto&referenciaId=5&clienteId=2
        [HttpGet("api/chat/mensajes")]
        public async Task<IActionResult> Mensajes(string tipo, int referenciaId, int clienteId = 0)
        {
            var tipoValido = ChatService.NormalizarTipo(tipo);
            if (tipoValido == null)
                return BadRequest(new { mensaje = "tipo debe ser Producto o Pedido" });

            var cliente = await _chatService.ResolverClienteAsync(User, tipoValido, referenciaId, clienteId);
            if (cliente == null)
                return NotFound(new { mensaje = "Conversación no encontrada" });

            var mensajes = await _chatRepository.ListarMensajesSP(cliente.Value, tipoValido, referenciaId);
            return Ok(mensajes);
        }
    }
}
