using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Proyecto_dsw1.Models;

namespace Proyecto_dsw1.Data
{
    /// <summary>
    /// Carga datos de prueba la primera vez que se ejecuta el proyecto
    /// (solo si las tablas están vacías). Así cualquier integrante del grupo
    /// ve categorías, productos y pedidos sin insertar nada a mano,
    /// y los gráficos de Productos y Pedidos muestran información.
    /// Cliente de prueba: cliente@protecciontotal.pe / Cliente@Prueba2026
    /// </summary>
    public static class DatosDePrueba
    {
        public static async Task CargarCatalogoAsync(AppDbContext context)
        {
            // Categorías: se agregan solo las que faltan (por nombre)
            var nombresCategorias = new (string nombre, string descripcion)[]
            {
                ("Protección personal", "Equipos de protección personal"),
                ("Seguridad del hogar", "Sensores, alarmas y cerraduras"),
                ("Equipamiento de emergencia", "Artículos para emergencias"),
                ("Primeros auxilios", "Botiquines y material médico")
            };

            var categorias = new List<int>();

            foreach (var c in nombresCategorias)
            {
                var categoria = await context.Categoria
                    .FirstOrDefaultAsync(x => x.nombre == c.nombre);

                if (categoria == null)
                {
                    categoria = new Categoria
                    {
                        nombre = c.nombre,
                        descripcion = c.descripcion,
                        requiereMayoriaEdad = false
                    };
                    context.Categoria.Add(categoria);
                    await context.SaveChangesAsync();
                }

                categorias.Add(categoria.Id);
            }

            int Categoria(int i) => categorias[i];

            // Productos: se agregan solo los que faltan (por SKU).
            // Así funciona también en una base que ya tenía algunos productos.
            var skusExistentes = await context.Producto
                .Select(p => p.sku)
                .ToListAsync();

            // Mismos SKU y nombres que Models/CatalogoPermitido.cs
            var productos = new (int cat, string sku, string nombre, string imagen, decimal precio, int stock)[]
            {
                (0, "PP-001", "Casco de seguridad", "casco", 45.90m, 30),
                (0, "PP-002", "Guantes de protección", "guantes", 19.90m, 50),
                (0, "PP-003", "Lentes de seguridad", "lentes", 24.50m, 4),
                (0, "PP-004", "Protectores auditivos", "protectores", 15.00m, 25),
                (0, "PP-005", "Chaleco reflectante", "chaleco", 29.90m, 3),
                (1, "SH-001", "Detector de humo", "detector-humo", 79.90m, 18),
                (1, "SH-002", "Sensor de movimiento", "sensor", 99.00m, 12),
                (1, "SH-003", "Alarma de puerta", "alarma", 59.90m, 2),
                (1, "SH-004", "Cerradura digital", "cerradura", 349.00m, 7),
                (1, "SH-005", "Detector de agua", "detector-agua", 69.90m, 9),
                (2, "EE-001", "Linterna recargable", "linterna", 39.90m, 40),
                (2, "EE-002", "Mochila de emergencia", "mochila", 189.00m, 6),
                (2, "EE-003", "Radio portátil", "radio", 85.00m, 11),
                (2, "EE-004", "Manta térmica", "manta", 12.90m, 60),
                (2, "EE-005", "Luz de emergencia", "luz", 49.90m, 5),
                (3, "PA-001", "Botiquín portátil", "botiquin", 65.00m, 20),
                (3, "PA-002", "Vendas elásticas", "vendas", 8.50m, 80),
                (3, "PA-003", "Gasas estériles", "gasas", 6.90m, 100),
                (3, "PA-004", "Termómetro digital", "termometro", 29.00m, 15),
                (3, "PA-005", "Compresa fría", "compresa", 9.90m, 1)
            };

            foreach (var p in productos)
            {
                if (skusExistentes.Contains(p.sku))
                    continue;

                context.Producto.Add(new Producto
                {
                    categoriaId = Categoria(p.cat),
                    sku = p.sku,
                    nombre = p.nombre,
                    descripcion = p.nombre + " para uso doméstico y laboral.",
                    precio = p.precio,
                    stock = p.stock,
                    imagenUrl = "/images/productos/" + p.imagen + ".jpg",
                    advertenciaLegal = "",
                    activo = true,
                    fechaRegistro = DateTime.Now
                });
            }

            await context.SaveChangesAsync();
        }

        // Pedidos de prueba repartidos en los últimos 6 meses
        public static async Task CargarPedidosAsync(AppDbContext context)
        {
            const string correo = "cliente@protecciontotal.pe";

            // Productos del catálogo de prueba, en el orden de los SKU
            var orden = CatalogoPermitido.Skus;
            var productos = (await context.Producto
                    .Where(p => orden.Contains(p.sku))
                    .ToListAsync())
                .OrderBy(p => Array.IndexOf(orden, p.sku))
                .ToList();

            if (productos.Count == 0)
                return;

            var cliente = await context.Usuarios.FirstOrDefaultAsync(u => u.correo == correo);
            if (cliente == null)
            {
                if (await context.Usuarios.AnyAsync(u => u.documentoIdentidad == "00000002"))
                    return;

                cliente = new Usuario
                {
                    nombre = "Cliente",
                    apellidos = "De Prueba",
                    correo = correo,
                    documentoIdentidad = "00000002",
                    celular = "900000002",
                    fechaNacimiento = new DateTime(1995, 5, 10),
                    RolId = 2,
                    activo = true,
                    fechaRegistro = DateTime.UtcNow
                };
                cliente.clave = new PasswordHasher<Usuario>()
                    .HashPassword(cliente, "Cliente@Prueba2026");

                context.Usuarios.Add(cliente);
                await context.SaveChangesAsync();
            }

            // ¿El cliente de prueba ya tiene pedidos?
            var pedidosPrevios = await context.Pedido
                .Where(p => p.usuarioId == cliente.Id)
                .Select(p => p.Id)
                .ToListAsync();

            if (pedidosPrevios.Count > 0)
            {
                int productosDistintos = await context.DetallePedido
                    .Where(d => pedidosPrevios.Contains(d.pedidoId))
                    .Select(d => d.productoId)
                    .Distinct()
                    .CountAsync();

                // Los pedidos de prueba ya están bien: no se toca nada
                if (productosDistintos >= 5 || productos.Count < 5)
                    return;

                // Pedidos de prueba de una versión anterior (usaban solo 1 o 2 productos):
                // se borran y se vuelven a crear con todo el catálogo
                context.Pago.RemoveRange(context.Pago.Where(pg => pedidosPrevios.Contains(pg.pedidoId)));
                context.DetallePedido.RemoveRange(context.DetallePedido.Where(d => pedidosPrevios.Contains(d.pedidoId)));
                context.Pedido.RemoveRange(context.Pedido.Where(p => pedidosPrevios.Contains(p.Id)));
                await context.SaveChangesAsync();
            }
            else if (await context.Pedido.AnyAsync())
            {
                // La base ya tiene pedidos reales: no se agregan pedidos de prueba
                return;
            }

            var direccion = await context.DireccionEnvio.FirstOrDefaultAsync(d => d.usuarioId == cliente.Id);
            if (direccion == null)
            {
                direccion = new DireccionEnvio
                {
                    usuarioId = cliente.Id,
                    direccion = "Av. Arequipa 1234",
                    ciudad = "Lima",
                    referencia = "Frente al parque",
                    telefono = "987654321"
                };
                context.DireccionEnvio.Add(direccion);
                await context.SaveChangesAsync();
            }

            // (meses atrás, estado, [(posición del producto, cantidad)])
            var pedidos = new (int mesesAtras, string estado, (int prod, int cant)[] items)[]
            {
                (5, "Entregado", new[] { (0, 2), (1, 3) }),
                (4, "Entregado", new[] { (5, 1) }),
                (4, "Entregado", new[] { (10, 2), (16, 4) }),
                (3, "Cancelado", new[] { (8, 1) }),
                (3, "Entregado", new[] { (15, 1), (17, 5), (1, 2) }),
                (3, "Enviado", new[] { (6, 1), (5, 2) }),
                (2, "Entregado", new[] { (0, 1), (10, 3) }),
                (1, "Pagado", new[] { (11, 1) }),
                (1, "Enviado", new[] { (1, 4), (13, 6) }),
                (1, "Pagado", new[] { (15, 2), (18, 1) }),
                (1, "Pendiente", new[] { (5, 1), (10, 1) }),
                (0, "Pendiente", new[] { (1, 2), (16, 3) })
            };

            int correlativo = 1;

            foreach (var pe in pedidos)
            {
                var fecha = DateTime.Today
                    .AddMonths(-pe.mesesAtras)
                    .AddDays(-(correlativo % 5))
                    .AddHours(10);

                var detalles = pe.items.Select(i =>
                {
                    var prod = productos[Math.Min(i.prod, productos.Count - 1)];
                    return new DetallePedido
                    {
                        productoId = prod.Id,
                        cantidad = i.cant,
                        precioUnitario = prod.precio,
                        subtotal = prod.precio * i.cant
                    };
                }).ToList();

                var pedido = new Pedido
                {
                    usuarioId = cliente.Id,
                    direccionEnvioId = direccion.Id,
                    numeroPedido = "PT-" + fecha.ToString("yyyyMM") + "-" + correlativo.ToString("000"),
                    total = detalles.Sum(d => d.subtotal),
                    estado = pe.estado,
                    aceptaTerminosLegales = true,
                    fechaPedido = fecha
                };

                context.Pedido.Add(pedido);
                await context.SaveChangesAsync();

                foreach (var d in detalles)
                    d.pedidoId = pedido.Id;

                context.DetallePedido.AddRange(detalles);

                if (pe.estado != "Pendiente")
                {
                    context.Pago.Add(new Pago
                    {
                        pedidoId = pedido.Id,
                        metodoPago = "Tarjeta",
                        codigoTransaccion = "DEMO-" + pedido.numeroPedido,
                        monto = pedido.total,
                        estadoPago = pe.estado == "Cancelado" ? "Reembolsado" : "Pagado",
                        fechaPago = fecha
                    });
                }

                await context.SaveChangesAsync();
                correlativo++;
            }
        }

        // Mensajes de ejemplo del chat en vivo (solo si no hay ninguno)
        public static async Task CargarChatAsync(AppDbContext context)
        {
            if (await context.MensajeChat.AnyAsync())
                return;

            var cliente = await context.Usuarios
                .FirstOrDefaultAsync(u => u.correo == "cliente@protecciontotal.pe");
            var admin = await context.Usuarios
                .Where(u => u.RolId == 1 && u.activo)
                .OrderBy(u => u.Id)
                .FirstOrDefaultAsync();
            var producto = await context.Producto.FirstOrDefaultAsync(p => p.sku == "PP-002");

            if (cliente == null || admin == null || producto == null)
                return;

            string nombreCliente = cliente.nombre + " " + cliente.apellidos;
            string nombreAdmin = admin.nombre + " " + admin.apellidos;
            var ahora = DateTime.Now;

            context.MensajeChat.AddRange(
                new MensajeChat
                {
                    clienteId = cliente.Id, tipo = "Producto", referenciaId = producto.Id,
                    emisorId = cliente.Id, emisorRol = "Cliente", emisorNombre = nombreCliente,
                    texto = "Hola, ¿los guantes de protección vienen en talla L?",
                    fechaEnvio = ahora.AddMinutes(-30), leido = true
                },
                new MensajeChat
                {
                    clienteId = cliente.Id, tipo = "Producto", referenciaId = producto.Id,
                    emisorId = admin.Id, emisorRol = "Administrador", emisorNombre = nombreAdmin,
                    texto = "¡Hola! Sí, tenemos tallas M, L y XL disponibles.",
                    fechaEnvio = ahora.AddMinutes(-28), leido = true
                });

            var pedido = await context.Pedido
                .Where(p => p.usuarioId == cliente.Id && p.estado == "Pendiente")
                .OrderByDescending(p => p.fechaPedido)
                .FirstOrDefaultAsync();

            if (pedido != null)
            {
                context.MensajeChat.Add(new MensajeChat
                {
                    clienteId = cliente.Id, tipo = "Pedido", referenciaId = pedido.Id,
                    emisorId = cliente.Id, emisorRol = "Cliente", emisorNombre = nombreCliente,
                    texto = "Buenas tardes, ¿cuándo llegará mi pedido?",
                    fechaEnvio = ahora.AddMinutes(-10), leido = false
                });
            }

            await context.SaveChangesAsync();
        }
    }
}
