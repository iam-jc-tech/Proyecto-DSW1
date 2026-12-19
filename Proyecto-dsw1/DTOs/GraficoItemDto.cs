namespace Proyecto_dsw1.DTOs
{
    // Un punto del gráfico: etiqueta (eje X), cantidad y monto/total
    public class GraficoItemDto
    {
        public string etiqueta { get; set; } = string.Empty;
        public int cantidad { get; set; }
        public decimal total { get; set; }
    }
}
