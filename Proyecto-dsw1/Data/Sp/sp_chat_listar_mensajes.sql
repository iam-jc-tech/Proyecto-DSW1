IF OBJECT_ID('dbo.sp_chat_listar_mensajes', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_chat_listar_mensajes;
GO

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
END
GO
