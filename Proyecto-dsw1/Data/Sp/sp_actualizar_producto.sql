IF OBJECT_ID('dbo.sp_actualizar_producto', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_actualizar_producto;
GO

CREATE PROCEDURE sp_actualizar_producto
(
	@Id INT,
	@categoriaId INT,
	@sku NVARCHAR(20),
	@nombre NVARCHAR(80),
	@descripcion NVARCHAR(500),
	@precio DECIMAL(10,2),
	@stock INT,
	@imagenUrl NVARCHAR(250) = NULL,
	@advertenciaLegal NVARCHAR(200) = NULL,
	@activo BIT = 1
)
AS
BEGIN
	UPDATE Producto SET
		categoriaId = @categoriaId,
		sku = @sku,
		nombre = @nombre,
		descripcion = @descripcion,
		precio = @precio,
		stock = @stock,
		imagenUrl = ISNULL(@imagenUrl, ''),
		advertenciaLegal = ISNULL(@advertenciaLegal, ''),
		activo = @activo
	WHERE Id = @Id
END
GO
