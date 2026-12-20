IF OBJECT_ID('dbo.sp_grafico_pedidos_por_mes', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_grafico_pedidos_por_mes;
GO

CREATE PROCEDURE sp_grafico_pedidos_por_mes
(
	@meses INT = 6 /* Últimos N meses */
)
AS
BEGIN
	SET NOCOUNT ON
	DECLARE @desde DATE = DATEADD(MONTH, -(@meses - 1),
	        DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))
	/* Pedidos y ventas por mes (sin contar cancelados en el monto) */
	SELECT CONCAT(YEAR(pe.fechaPedido), '-',
	              RIGHT('0' + CAST(MONTH(pe.fechaPedido) AS VARCHAR(2)), 2)) AS etiqueta,
	       COUNT(*) AS cantidad,
	       CAST(ISNULL(SUM(CASE WHEN pe.estado <> 'Cancelado' THEN pe.total END), 0)
	            AS DECIMAL(12,2)) AS total
	FROM Pedido pe
	WHERE pe.fechaPedido >= @desde
	GROUP BY YEAR(pe.fechaPedido), MONTH(pe.fechaPedido)
	ORDER BY YEAR(pe.fechaPedido), MONTH(pe.fechaPedido)
END
GO
