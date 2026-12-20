namespace Proyecto_dsw1.DTOs
{
    
    public class ConversacionChatDto
    {
        public int clienteId { get; set; }
        public string clienteNombre { get; set; } = string.Empty;
        public string tipo { get; set; } = string.Empty;
        public int referenciaId { get; set; }
        public string referenciaNombre { get; set; } = string.Empty;
        public string ultimoMensaje { get; set; } = string.Empty;
        public string ultimoEmisorRol { get; set; } = string.Empty;
        public DateTime ultimaFecha { get; set; }
        public int noLeidos { get; set; }
    }
}
