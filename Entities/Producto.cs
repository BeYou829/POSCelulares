using POSCelulares.Entities.Common;

namespace POSCelulares.Entities
{
    public class Producto : BaseAuditable
    {
        public string Marca { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;
        public Estado Estado { get; set; }
        public decimal Precio { get; set; }
        public string? IMEI { get; set; }
        public int CategoriaId { get; set; }
        public Categoria Categoria { get; set; }
        public ICollection<DetalleVenta> DetallesVenta { get; set; } = new List<DetalleVenta>();
    }
    public enum Estado
    {
        Disponible = 1,
        Vendido = 2,
        Defectuoso = 3,
        Reparacion = 4
    }
}
