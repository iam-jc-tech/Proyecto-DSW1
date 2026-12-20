using Grpc.Core;
using Microsoft.AspNetCore.Authorization;
using Proyecto_dsw1.Grpc;
using Proyecto_dsw1.Models;
using Proyecto_dsw1.Repositories;

namespace Proyecto_dsw1.Services
{
    // Servicio gRPC de Productos. Usa ProductoRepository (procedimientos almacenados).
    [AllowAnonymous]
    public class ProductoGrpcService : ProductoService.ProductoServiceBase
    {
        private readonly ProductoRepository _repo;
        private readonly ILogger<ProductoGrpcService> _logger;

        public ProductoGrpcService(ProductoRepository repo, ILogger<ProductoGrpcService> logger)
        {
            _repo = repo;
            _logger = logger;
        }

        public override async Task<ProductoResponse> ObtenerProducto(ProductoRequest request, ServerCallContext context)
        {
            var producto = await _repo.ObtenerProductoSP(request.Id);
            if (producto == null)
            {
                throw new RpcException(new Status(StatusCode.NotFound, $"No existe el producto con Id {request.Id}"));
            }

            var respuesta = Convertir(producto);
            respuesta.Mensaje = "Producto encontrado";
            return respuesta;
        }

        public override async Task<ProductoResponse> CrearProducto(ProductoCrearRequest request, ServerCallContext context)
        {
            try
            {
                var nuevoProducto = new Producto
                {
                    categoriaId = request.CategoriaId,
                    sku = request.Sku,
                    nombre = request.Nombre,
                    descripcion = request.Descripcion,
                    precio = (decimal)request.Precio,
                    stock = request.Stock,
                    imagenUrl = request.ImagenUrl,
                    advertenciaLegal = request.AdvertenciaLegal,
                    activo = request.Activo
                };
                await _repo.AgregarProductoSP(nuevoProducto);

                var respuesta = Convertir(nuevoProducto);
                respuesta.Mensaje = "Producto creado correctamente";
                return respuesta;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear producto");
                throw new RpcException(new Status(StatusCode.Internal, "Error al crear producto"));
            }
        }

        public override async Task<ProductoResponse> ActualizarProducto(ProductoActualizarRequest request, ServerCallContext context)
        {
            var producto = new Producto
            {
                Id = request.Id,
                categoriaId = request.CategoriaId,
                sku = request.Sku,
                nombre = request.Nombre,
                descripcion = request.Descripcion,
                precio = (decimal)request.Precio,
                stock = request.Stock,
                imagenUrl = request.ImagenUrl,
                advertenciaLegal = request.AdvertenciaLegal,
                activo = request.Activo
            };

            bool actualizado;
            try
            {
                actualizado = await _repo.ActualizarProductoSP(producto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar producto");
                throw new RpcException(new Status(StatusCode.Internal, "Error al actualizar producto"));
            }

            if (!actualizado)
            {
                throw new RpcException(new Status(StatusCode.NotFound, $"No existe el producto con Id {request.Id}"));
            }

            var respuesta = Convertir(producto);
            respuesta.Mensaje = "Producto actualizado correctamente";
            return respuesta;
        }

        public override async Task<EliminarResponse> EliminarProducto(ProductoRequest request, ServerCallContext context)
        {
            try
            {
                bool eliminado = await _repo.EliminarProductoSP(request.Id);
                return new EliminarResponse
                {
                    Success = eliminado,
                    Mensaje = eliminado ? "Producto eliminado correctamente" : "Producto no encontrado"
                };
            }
            catch (Exception ex)
            {
                // Puede fallar si el producto tiene pedidos asociados (llave foránea)
                _logger.LogError(ex, "Error al eliminar producto");
                return new EliminarResponse
                {
                    Success = false,
                    Mensaje = "No se pudo eliminar: el producto tiene datos relacionados"
                };
            }
        }

        public override async Task<ListarProductosResponse> ListarProductos(ListarRequest request, ServerCallContext context)
        {
            int page = request.Page < 1 ? 1 : request.Page;
            int pageSize = request.PageSize < 1 ? 5 : request.PageSize;

            var (productos, total) = await _repo.ObtenerProductosPaginadosSP(page, pageSize, request.Nombre);

            var respuesta = new ListarProductosResponse
            {
                TotalRegistros = total,
                PaginaActual = page,
                TotalPaginas = (int)Math.Ceiling((double)total / pageSize)
            };
            respuesta.Productos.AddRange(productos.Select(Convertir));
            return respuesta;
        }

        private static ProductoResponse Convertir(Producto p)
        {
            return new ProductoResponse
            {
                Id = p.Id,
                CategoriaId = p.categoriaId,
                Categoria = p.categoria?.nombre ?? "",
                Sku = p.sku ?? "",
                Nombre = p.nombre ?? "",
                Descripcion = p.descripcion ?? "",
                Precio = (double)p.precio,
                Stock = p.stock,
                ImagenUrl = p.imagenUrl ?? "",
                AdvertenciaLegal = p.advertenciaLegal ?? "",
                Activo = p.activo
            };
        }
    }
}
