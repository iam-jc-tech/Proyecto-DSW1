using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Proyecto_dsw1.Migrations
{
    /// <inheritdoc />
    public partial class ProcedimientosAlmacenados : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Crea los procedimientos almacenados de Data/Sp
            // Se borra y se vuelve a crear: funciona en cualquier versión de SQL Server
            // (CREATE OR ALTER no existe en SQL Server 2014/LocalDB antiguo)
            migrationBuilder.Sql("IF OBJECT_ID('dbo.sp_listar_productos_paginados', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_listar_productos_paginados;");
            migrationBuilder.Sql(@"
CREATE PROCEDURE sp_listar_productos_paginados
(
	@pageSize INT = 5, /* Cantidad de elementos por página */
	@page INT = 1      /* Índice de la página */
)
AS
BEGIN
	SET NOCOUNT ON /* Desactiva el conteo de filas AFECTADAS */
	DECLARE @inicio INT = (@page - 1) * @pageSize /* Variable inicio de página */
	SELECT p.Id, p.categoriaId, p.sku, p.nombre, p.descripcion, p.precio, p.stock,
	       p.imagenUrl, p.advertenciaLegal, p.activo, p.fechaRegistro,
	       c.nombre AS categoriaNombre
	FROM Producto p
	INNER JOIN Categoria c ON c.Id = p.categoriaId
	ORDER BY p.nombre
	OFFSET @inicio ROWS            /* Inicio de la paginación */
	FETCH NEXT @pageSize ROWS ONLY; /* Elementos paginados */
	SELECT COUNT(*) FROM Producto;  /* Total de registros */
END");

            // Se borra y se vuelve a crear: funciona en cualquier versión de SQL Server
            // (CREATE OR ALTER no existe en SQL Server 2014/LocalDB antiguo)
            migrationBuilder.Sql("IF OBJECT_ID('dbo.sp_buscar_productos_paginados', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_buscar_productos_paginados;");
            migrationBuilder.Sql(@"
CREATE PROCEDURE sp_buscar_productos_paginados
(
	@pageSize INT = 5,              /* Cantidad de elementos por página */
	@page INT = 1,                  /* Índice de la página */
	@nombre NVARCHAR(80) = ''       /* Texto a buscar en nombre o SKU */
)
AS
BEGIN
	SET NOCOUNT ON
	DECLARE @inicio INT = (@page - 1) * @pageSize
	SELECT p.Id, p.categoriaId, p.sku, p.nombre, p.descripcion, p.precio, p.stock,
	       p.imagenUrl, p.advertenciaLegal, p.activo, p.fechaRegistro,
	       c.nombre AS categoriaNombre
	FROM Producto p
	INNER JOIN Categoria c ON c.Id = p.categoriaId
	WHERE p.nombre LIKE '%' + @nombre + '%' OR p.sku LIKE '%' + @nombre + '%'
	ORDER BY p.nombre
	OFFSET @inicio ROWS
	FETCH NEXT @pageSize ROWS ONLY;
	SELECT COUNT(*) FROM Producto p
	WHERE p.nombre LIKE '%' + @nombre + '%' OR p.sku LIKE '%' + @nombre + '%';
END");

            // Se borra y se vuelve a crear: funciona en cualquier versión de SQL Server
            // (CREATE OR ALTER no existe en SQL Server 2014/LocalDB antiguo)
            migrationBuilder.Sql("IF OBJECT_ID('dbo.sp_obtener_producto', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_obtener_producto;");
            migrationBuilder.Sql(@"
CREATE PROCEDURE sp_obtener_producto
(
	@Id INT
)
AS
BEGIN
	SET NOCOUNT ON
	SELECT p.Id, p.categoriaId, p.sku, p.nombre, p.descripcion, p.precio, p.stock,
	       p.imagenUrl, p.advertenciaLegal, p.activo, p.fechaRegistro,
	       c.nombre AS categoriaNombre
	FROM Producto p
	INNER JOIN Categoria c ON c.Id = p.categoriaId
	WHERE p.Id = @Id
END");

            // Se borra y se vuelve a crear: funciona en cualquier versión de SQL Server
            // (CREATE OR ALTER no existe en SQL Server 2014/LocalDB antiguo)
            migrationBuilder.Sql("IF OBJECT_ID('dbo.sp_agregar_producto', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_agregar_producto;");
            migrationBuilder.Sql(@"
CREATE PROCEDURE sp_agregar_producto
(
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
	SET NOCOUNT ON
	INSERT INTO Producto(categoriaId, sku, nombre, descripcion, precio, stock,
	                     imagenUrl, advertenciaLegal, activo, fechaRegistro)
	VALUES (@categoriaId, @sku, @nombre, @descripcion, @precio, @stock,
	        ISNULL(@imagenUrl, ''), ISNULL(@advertenciaLegal, ''), @activo, GETDATE());
	SELECT CAST(SCOPE_IDENTITY() AS INT); /* Devuelve el Id generado */
END");

            // Se borra y se vuelve a crear: funciona en cualquier versión de SQL Server
            // (CREATE OR ALTER no existe en SQL Server 2014/LocalDB antiguo)
            migrationBuilder.Sql("IF OBJECT_ID('dbo.sp_actualizar_producto', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_actualizar_producto;");
            migrationBuilder.Sql(@"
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
END");

            // Se borra y se vuelve a crear: funciona en cualquier versión de SQL Server
            // (CREATE OR ALTER no existe en SQL Server 2014/LocalDB antiguo)
            migrationBuilder.Sql("IF OBJECT_ID('dbo.sp_eliminar_producto', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_eliminar_producto;");
            migrationBuilder.Sql(@"
CREATE PROCEDURE sp_eliminar_producto
(
	@Id INT
)
AS
BEGIN
	DELETE FROM Producto WHERE Id = @Id
END");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("IF OBJECT_ID('dbo.sp_listar_productos_paginados', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_listar_productos_paginados;");
            migrationBuilder.Sql("IF OBJECT_ID('dbo.sp_buscar_productos_paginados', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_buscar_productos_paginados;");
            migrationBuilder.Sql("IF OBJECT_ID('dbo.sp_obtener_producto', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_obtener_producto;");
            migrationBuilder.Sql("IF OBJECT_ID('dbo.sp_agregar_producto', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_agregar_producto;");
            migrationBuilder.Sql("IF OBJECT_ID('dbo.sp_actualizar_producto', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_actualizar_producto;");
            migrationBuilder.Sql("IF OBJECT_ID('dbo.sp_eliminar_producto', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_eliminar_producto;");
        }
    }
}
