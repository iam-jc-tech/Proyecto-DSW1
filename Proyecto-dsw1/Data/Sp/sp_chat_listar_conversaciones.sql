IF OBJECT_ID('dbo.sp_chat_listar_conversaciones', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_chat_listar_conversaciones;
GO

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
END
GO
