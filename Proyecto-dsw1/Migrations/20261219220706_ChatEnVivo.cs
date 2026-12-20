using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Proyecto_dsw1.Migrations
{
    /// <inheritdoc />
    public partial class ChatEnVivo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MensajeChat",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    clienteId = table.Column<int>(type: "int", nullable: false),
                    tipo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    referenciaId = table.Column<int>(type: "int", nullable: false),
                    emisorId = table.Column<int>(type: "int", nullable: false),
                    emisorRol = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    emisorNombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    texto = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    fechaEnvio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    leido = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MensajeChat", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MensajeChat_Usuarios_clienteId",
                        column: x => x.clienteId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MensajeChat_clienteId_tipo_referenciaId",
                table: "MensajeChat",
                columns: new[] { "clienteId", "tipo", "referenciaId" });

            // Procedimientos almacenados del chat en vivo (Data/Sp/sp_chat_*.sql)
            migrationBuilder.Sql("IF OBJECT_ID('dbo.sp_chat_guardar_mensaje', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_chat_guardar_mensaje;");
            migrationBuilder.Sql(@"
CREATE PROCEDURE sp_chat_guardar_mensaje
(
	@clienteId INT,
	@tipo NVARCHAR(20),          /* Producto | Pedido */
	@referenciaId INT,           /* Id del producto o del pedido */
	@emisorId INT,
	@emisorRol NVARCHAR(20),     /* Cliente | Administrador */
	@emisorNombre NVARCHAR(100),
	@texto NVARCHAR(500)
)
AS
BEGIN
	SET NOCOUNT ON
	INSERT INTO MensajeChat(clienteId, tipo, referenciaId, emisorId, emisorRol,
	                        emisorNombre, texto, fechaEnvio, leido)
	VALUES (@clienteId, @tipo, @referenciaId, @emisorId, @emisorRol,
	        @emisorNombre, @texto, GETDATE(), 0);
	/* Devuelve el mensaje guardado */
	SELECT Id, clienteId, tipo, referenciaId, emisorId, emisorRol,
	       emisorNombre, texto, fechaEnvio, leido
	FROM MensajeChat
	WHERE Id = CAST(SCOPE_IDENTITY() AS INT);
END");

            migrationBuilder.Sql("IF OBJECT_ID('dbo.sp_chat_listar_mensajes', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_chat_listar_mensajes;");
            migrationBuilder.Sql(@"
CREATE PROCEDURE sp_chat_listar_mensajes
(
	@clienteId INT,
	@tipo NVARCHAR(20),
	@referenciaId INT
)
AS
BEGIN
	SET NOCOUNT ON
	/* Historial de una conversación, del más antiguo al más reciente */
	SELECT Id, clienteId, tipo, referenciaId, emisorId, emisorRol,
	       emisorNombre, texto, fechaEnvio, leido
	FROM MensajeChat
	WHERE clienteId = @clienteId AND tipo = @tipo AND referenciaId = @referenciaId
	ORDER BY fechaEnvio, Id
END");

            migrationBuilder.Sql("IF OBJECT_ID('dbo.sp_chat_listar_conversaciones', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_chat_listar_conversaciones;");
            migrationBuilder.Sql(@"
CREATE PROCEDURE sp_chat_listar_conversaciones
(
	@clienteId INT = NULL,      /* NULL = todas (administrador) */
	@lectorRol NVARCHAR(20) = 'Administrador'
)
AS
BEGIN
	SET NOCOUNT ON
	/* Una fila por conversación con su último mensaje y los no leídos */
	;WITH ultimos AS
	(
		SELECT m.*,
		       ROW_NUMBER() OVER (PARTITION BY m.clienteId, m.tipo, m.referenciaId
		                          ORDER BY m.fechaEnvio DESC, m.Id DESC) AS fila
		FROM MensajeChat m
		WHERE @clienteId IS NULL OR m.clienteId = @clienteId
	)
	SELECT u.clienteId,
	       CONCAT(c.nombre, ' ', c.apellidos) AS clienteNombre,
	       u.tipo,
	       u.referenciaId,
	       CASE WHEN u.tipo = 'Producto' THEN ISNULL(p.nombre, 'Producto eliminado')
	            ELSE ISNULL('Pedido ' + pe.numeroPedido, 'Pedido eliminado') END AS referenciaNombre,
	       u.texto AS ultimoMensaje,
	       u.emisorRol AS ultimoEmisorRol,
	       u.fechaEnvio AS ultimaFecha,
	       (SELECT COUNT(*) FROM MensajeChat x
	        WHERE x.clienteId = u.clienteId AND x.tipo = u.tipo
	          AND x.referenciaId = u.referenciaId
	          AND x.leido = 0 AND x.emisorRol <> @lectorRol) AS noLeidos
	FROM ultimos u
	INNER JOIN Usuarios c ON c.Id = u.clienteId
	LEFT JOIN Producto p ON u.tipo = 'Producto' AND p.Id = u.referenciaId
	LEFT JOIN Pedido pe ON u.tipo = 'Pedido' AND pe.Id = u.referenciaId
	WHERE u.fila = 1
	ORDER BY u.fechaEnvio DESC
END");

            migrationBuilder.Sql("IF OBJECT_ID('dbo.sp_chat_marcar_leidos', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_chat_marcar_leidos;");
            migrationBuilder.Sql(@"
CREATE PROCEDURE sp_chat_marcar_leidos
(
	@clienteId INT,
	@tipo NVARCHAR(20),
	@referenciaId INT,
	@lectorRol NVARCHAR(20)     /* marca como leídos los mensajes del OTRO rol */
)
AS
BEGIN
	UPDATE MensajeChat SET leido = 1
	WHERE clienteId = @clienteId AND tipo = @tipo AND referenciaId = @referenciaId
	  AND emisorRol <> @lectorRol AND leido = 0
END");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("IF OBJECT_ID('dbo.sp_chat_guardar_mensaje', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_chat_guardar_mensaje;");
            migrationBuilder.Sql("IF OBJECT_ID('dbo.sp_chat_listar_mensajes', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_chat_listar_mensajes;");
            migrationBuilder.Sql("IF OBJECT_ID('dbo.sp_chat_listar_conversaciones', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_chat_listar_conversaciones;");
            migrationBuilder.Sql("IF OBJECT_ID('dbo.sp_chat_marcar_leidos', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_chat_marcar_leidos;");

            migrationBuilder.DropTable(
                name: "MensajeChat");
        }
    }
}
