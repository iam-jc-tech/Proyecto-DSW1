using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Proyecto_dsw1.Models;
using Proyecto_dsw1.Repositories;
using Proyecto_dsw1.Services;

namespace Proyecto_dsw1.Hubs
{
    /// <summary>
    /// Hub de SignalR del CHAT EN VIVO (ruta: /chatHub).
    /// Cliente y administrador se conectan aquí; los mensajes se guardan
    /// con procedimientos almacenados (ChatRepository) y se envían al instante
    /// a todos los que tienen abierta la misma conversación.
    /// Métodos que llama el navegador:  UnirseConversacion, SalirConversacion, EnviarMensaje
    /// Eventos que recibe el navegador: RecibirMensaje, ActualizarBandeja
    /// </summary>
    [Authorize(Roles = "Administrador,Cliente")]
    public class ChatHub : Hub
    {
        private readonly ChatRepository _chatRepository;
        private readonly ChatService _chatService;

        public ChatHub(ChatRepository chatRepository, ChatService chatService)
        {
            _chatRepository = chatRepository;
            _chatService = chatService;
        }

        public override async Task OnConnectedAsync()
        {
            // Los administradores reciben avisos de cualquier conversación (bandeja)
            if (ChatService.EsAdmin(Context.User!))
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, ChatService.GrupoAdministradores);
            }

            await base.OnConnectedAsync();
        }

        // Entra a una conversación y devuelve su historial
        public async Task<List<MensajeChat>> UnirseConversacion(string tipo, int referenciaId, int clienteId)
        {
            var (tipoValido, cliente) = await ValidarAsync(tipo, referenciaId, clienteId);

            await Groups.AddToGroupAsync(Context.ConnectionId,
                ChatService.Grupo(cliente, tipoValido, referenciaId));

            await _chatRepository.MarcarLeidosSP(cliente, tipoValido, referenciaId, Rol());

            return await _chatRepository.ListarMensajesSP(cliente, tipoValido, referenciaId);
        }

        public async Task SalirConversacion(string tipo, int referenciaId, int clienteId)
        {
            var tipoValido = ChatService.NormalizarTipo(tipo);
            if (tipoValido == null) return;

            await Groups.RemoveFromGroupAsync(Context.ConnectionId,
                ChatService.Grupo(clienteId, tipoValido, referenciaId));
        }

        // Guarda el mensaje (SP) y lo envía en vivo
        public async Task EnviarMensaje(string tipo, int referenciaId, int clienteId, string texto)
        {
            texto = (texto ?? string.Empty).Trim();

            if (texto.Length == 0)
                throw new HubException("Escribe un mensaje.");

            if (texto.Length > 500)
                throw new HubException("El mensaje no puede superar los 500 caracteres.");

            var (tipoValido, cliente) = await ValidarAsync(tipo, referenciaId, clienteId);

            var mensaje = await _chatRepository.GuardarMensajeSP(new MensajeChat
            {
                clienteId = cliente,
                tipo = tipoValido,
                referenciaId = referenciaId,
                emisorId = ChatService.UsuarioId(Context.User!)!.Value,
                emisorRol = Rol(),
                emisorNombre = Context.User!.FindFirstValue(ClaimTypes.Name) ?? Rol(),
                texto = texto
            });

            // 1) A todos los que tienen abierta esta conversación
            await Clients.Group(ChatService.Grupo(cliente, tipoValido, referenciaId))
                .SendAsync("RecibirMensaje", mensaje);

            // 2) Aviso para refrescar la bandeja de los administradores
            await Clients.Group(ChatService.GrupoAdministradores)
                .SendAsync("ActualizarBandeja", mensaje);
        }

        private string Rol() => ChatService.EsAdmin(Context.User!) ? "Administrador" : "Cliente";

        private async Task<(string tipo, int clienteId)> ValidarAsync(string tipo, int referenciaId, int clienteId)
        {
            var tipoValido = ChatService.NormalizarTipo(tipo)
                ?? throw new HubException("Tipo de conversación no válido.");

            var cliente = await _chatService.ResolverClienteAsync(
                Context.User!, tipoValido, referenciaId, clienteId);

            if (cliente == null)
                throw new HubException("No tienes acceso a esta conversación.");

            return (tipoValido, cliente.Value);
        }
    }
}
