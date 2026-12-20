IF OBJECT_ID('dbo.sp_chat_guardar_mensaje', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_chat_guardar_mensaje;
GO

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
END
GO
