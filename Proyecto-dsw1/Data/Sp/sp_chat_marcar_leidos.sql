IF OBJECT_ID('dbo.sp_chat_marcar_leidos', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_chat_marcar_leidos;
GO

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
END
GO
