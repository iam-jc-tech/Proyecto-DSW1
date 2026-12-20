using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto_dsw1.Data;
using Proyecto_dsw1.DTOs;
using Proyecto_dsw1.Models;
using System.Security.Claims;
using System.Data;

namespace Proyecto_dsw1.Controllers
{
    [Authorize(Roles = "Cliente")]
    public class CompraController : Controller
    {
        private readonly AppDbContext _context;

        public CompraController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Confirmar(
            [FromBody] ConfirmarCompraDto dto)
        {
            if (dto == null || !ModelState.IsValid)
            {
                return BadRequest(new
                {
                    mensaje = "Revisa los datos del pedido."
                });
            }

            if (!dto.aceptaTerminos)
            {
                return BadRequest(new
                {
                    mensaje = "Debes aceptar las condiciones."
                });
            }

            if (dto.productos == null ||
                dto.productos.Count == 0 ||
                dto.productos.Count > 100)
            {
                return BadRequest(new
                {
                    mensaje = "Revisa los productos del carrito."
                });
            }

            if (dto.productos.Select(p => p.id)
                .Distinct().Count() != dto.productos.Count)
            {
                return BadRequest(new
                {
                    mensaje = "Existen productos duplicados."
                });
            }

            var metodosPermitidos = new[]
            {
                "Tarjeta",
                "Yape / Plin",
                "Contra entrega"
            };

            if (!metodosPermitidos.Contains(dto.metodoPago))
            {
                return BadRequest(new
                {
                    mensaje = "Método de pago inválido."
                });
            }

            var claim = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(claim, out int usuarioId))
            {
                return Unauthorized();
            }

            await using var transaccion =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                var usuario = await _context.Usuarios
                    .FirstOrDefaultAsync(u =>
                        u.Id == usuarioId &&
                        u.activo &&
                        u.RolId == 2);

                if (usuario == null)
                {
                    return Unauthorized();
                }

                decimal total = 0;

                var detalles = new List<DetallePedido>();

                foreach (var articulo in dto.productos)
                {
                    var producto = await _context.Producto
                        .FirstOrDefaultAsync(p =>
                            p.Id == articulo.id);

                    if (producto == null || !producto.activo)
                    {
                        return BadRequest(new
                        {
                            mensaje = "Producto no disponible."
                        });
                    }

                    // Validar productos convencionales permitidos
                    if (!CatalogoPermitido.EsPermitido(producto))
                    {
                        return BadRequest(new
                        {
                            mensaje = "Artículo no habilitado."
                        });
                    }

                    // Validar cantidad, stock y precio
                    if (articulo.cantidad < 1 ||
                        articulo.cantidad > 100 ||
                        producto.stock < articulo.cantidad ||
                        producto.precio <= 0)
                    {
                        return BadRequest(new
                        {
                            mensaje = "Stock o precio inválido para "
                                + producto.nombre
                        });
                    }

                    decimal subtotal =
                        producto.precio * articulo.cantidad;

                    total += subtotal;

                    detalles.Add(new DetallePedido
                    {
                        productoId = producto.Id,
                        cantidad = articulo.cantidad,
                        precioUnitario = producto.precio,
                        subtotal = subtotal
                    });

                    // Descontar stock
                    producto.stock -= articulo.cantidad;
                }

                if (total < 0.10m || total > 999999.99m)
                {
                    return BadRequest(new
                    {
                        mensaje = "El total no es válido."
                    });
                }

                // Registrar dirección de entrega
                var direccion = new DireccionEnvio
                {
                    usuarioId = usuarioId,
                    direccion = dto.direccion.Trim(),
                    ciudad = dto.ciudad.Trim(),
                    referencia = dto.referencia?.Trim() ?? "",
                    telefono = dto.telefono.Trim()
                };

                _context.DireccionEnvio.Add(direccion);

                await _context.SaveChangesAsync();

                // Registrar pedido
                var pedido = new Pedido
                {
                    usuarioId = usuarioId,
                    direccionEnvioId = direccion.Id,

                    numeroPedido = "PT-" +
                        Guid.NewGuid().ToString("N")
                            .Substring(0, 16)
                            .ToUpperInvariant(),

                    total = total,
                    estado = "Pendiente",
                    aceptaTerminosLegales = true,
                    fechaPedido = DateTime.Now
                };

                _context.Pedido.Add(pedido);

                await _context.SaveChangesAsync();

                // Registrar detalle del pedido
                foreach (var detalle in detalles)
                {
                    detalle.pedidoId = pedido.Id;

                    _context.DetallePedido.Add(detalle);
                }

                // Registrar método de pago de demostración
                var pago = new Pago
                {
                    pedidoId = pedido.Id,
                    metodoPago = dto.metodoPago,
                    codigoTransaccion = "DEMO-" + pedido.numeroPedido,
                    monto = 0,
                    estadoPago = "Pendiente",
                    fechaPago = DateTime.Now
                };

                _context.Pago.Add(pago);

                await _context.SaveChangesAsync();

                // Confirmar los cambios en SQL Server
                await transaccion.CommitAsync();

                return Ok(new
                {
                    mensaje = "Pedido confirmado",
                    numeroPedido = pedido.numeroPedido,
                    total = pedido.total,
                    metodoPago = dto.metodoPago
                });
            }
            catch (Exception)
            {
                await transaccion.RollbackAsync();

                return StatusCode(500, new
                {
                    mensaje = "No se pudo registrar el pedido. Intenta nuevamente."
                });
            }
        }
    }
}