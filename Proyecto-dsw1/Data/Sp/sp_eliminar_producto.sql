IF OBJECT_ID('dbo.sp_eliminar_producto', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_eliminar_producto;
GO

CREATE PROCEDURE sp_eliminar_producto
(
	@Id INT
)
AS
BEGIN
	DELETE FROM Producto WHERE Id = @Id
END
GO
