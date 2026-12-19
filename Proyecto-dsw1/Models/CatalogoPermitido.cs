namespace Proyecto_dsw1.Models
{
    public static class CatalogoPermitido
    {
        private static readonly Dictionary<string, string>
            Productos = new()
            {
                // Protección personal
                { "PP-001", "Casco de seguridad" },
                { "PP-002", "Guantes de protección" },
                { "PP-003", "Lentes de seguridad" },
                { "PP-004", "Protectores auditivos" },
                { "PP-005", "Chaleco reflectante" },

                // Seguridad del hogar
                { "SH-001", "Detector de humo" },
                { "SH-002", "Sensor de movimiento" },
                { "SH-003", "Alarma de puerta" },
                { "SH-004", "Cerradura digital" },
                { "SH-005", "Detector de agua" },

                // Equipamiento de emergencia
                { "EE-001", "Linterna recargable" },
                { "EE-002", "Mochila de emergencia" },
                { "EE-003", "Radio portátil" },
                { "EE-004", "Manta térmica" },
                { "EE-005", "Luz de emergencia" },

                // Primeros auxilios
                { "PA-001", "Botiquín portátil" },
                { "PA-002", "Vendas elásticas" },
                { "PA-003", "Gasas estériles" },
                { "PA-004", "Termómetro digital" },
                { "PA-005", "Compresa fría" }
            };

        // SKU del catálogo en orden (lo usa Data/DatosDePrueba.cs)
        public static string[] Skus => Productos.Keys.ToArray();

        public static bool EsPermitido(Producto producto)
        {
            return producto != null &&
                   producto.activo &&
                   producto.sku != null &&
                   Productos.TryGetValue(
                       producto.sku, out var nombre) &&
                   producto.nombre == nombre;
        }
    }
}