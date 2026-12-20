using System.Data;
using Microsoft.Data.SqlClient;
using Proyecto_dsw1.DTOs;
using Proyecto_dsw1.Models;

namespace Proyecto_dsw1.Repositories
{
    // Repositorio del chat en vivo: ADO.NET + procedimientos almacenados
    // (los scripts están en Data/Sp/sp_chat_*.sql)
    public class ChatRepository
    {
        private readonly string _connectionString;

        public ChatRepository(IConfiguration configuracion)
        {
            _connectionString = configuracion.GetConnectionString("DefaultConnection")!;
        }

        // Guarda un mensaje y lo devuelve con su Id y fecha
        public async Task<MensajeChat> GuardarMensajeSP(MensajeChat m)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("dbo.sp_chat_guardar_mensaje", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@clienteId", m.clienteId);
                cmd.Parameters.AddWithValue("@tipo", m.tipo);
                cmd.Parameters.AddWithValue("@referenciaId", m.referenciaId);
                cmd.Parameters.AddWithValue("@emisorId", m.emisorId);
                cmd.Parameters.AddWithValue("@emisorRol", m.emisorRol);
                cmd.Parameters.AddWithValue("@emisorNombre", m.emisorNombre);
                cmd.Parameters.AddWithValue("@texto", m.texto);

                await conn.OpenAsync();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    await reader.ReadAsync();
                    return Mapear(reader);
                }
            }
        }

        // Historial de una conversación
        public async Task<List<MensajeChat>> ListarMensajesSP(int clienteId, string tipo, int referenciaId)
        {
            var lista = new List<MensajeChat>();

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("dbo.sp_chat_listar_mensajes", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@clienteId", clienteId);
                cmd.Parameters.AddWithValue("@tipo", tipo);
                cmd.Parameters.AddWithValue("@referenciaId", referenciaId);

                await conn.OpenAsync();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        lista.Add(Mapear(reader));
                    }
                }
            }

            return lista;
        }

        // Conversaciones: todas (clienteId = null) o solo las de un cliente
        public async Task<List<ConversacionChatDto>> ListarConversacionesSP(int? clienteId, string lectorRol)
        {
            var lista = new List<ConversacionChatDto>();

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("dbo.sp_chat_listar_conversaciones", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@clienteId", (object?)clienteId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@lectorRol", lectorRol);

                await conn.OpenAsync();
                using (var r = await cmd.ExecuteReaderAsync())
                {
                    while (await r.ReadAsync())
                    {
                        lista.Add(new ConversacionChatDto
                        {
                            clienteId = r.GetInt32(0),
                            clienteNombre = r.GetString(1),
                            tipo = r.GetString(2),
                            referenciaId = r.GetInt32(3),
                            referenciaNombre = r.GetString(4),
                            ultimoMensaje = r.GetString(5),
                            ultimoEmisorRol = r.GetString(6),
                            ultimaFecha = r.GetDateTime(7),
                            noLeidos = r.GetInt32(8)
                        });
                    }
                }
            }

            return lista;
        }

        // Marca como leídos los mensajes que envió la otra persona
        public async Task MarcarLeidosSP(int clienteId, string tipo, int referenciaId, string lectorRol)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("dbo.sp_chat_marcar_leidos", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@clienteId", clienteId);
                cmd.Parameters.AddWithValue("@tipo", tipo);
                cmd.Parameters.AddWithValue("@referenciaId", referenciaId);
                cmd.Parameters.AddWithValue("@lectorRol", lectorRol);

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }

        private static MensajeChat Mapear(SqlDataReader r)
        {
            return new MensajeChat
            {
                Id = r.GetInt32(0),
                clienteId = r.GetInt32(1),
                tipo = r.GetString(2),
                referenciaId = r.GetInt32(3),
                emisorId = r.GetInt32(4),
                emisorRol = r.GetString(5),
                emisorNombre = r.GetString(6),
                texto = r.GetString(7),
                fechaEnvio = r.GetDateTime(8),
                leido = r.GetBoolean(9)
            };
        }
    }
}
