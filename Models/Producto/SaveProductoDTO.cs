using POSCelulares.Entities;

namespace POSCelulares.Models.Producto
{
    public class SaveProductoDTO
    {
        public int Id { get; set; }
        public string Marca { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public string? IMEI { get; set; }
        public Estado Estado { get; set; }
        public int CategoriaId { get; set; }
    }
}
