namespace POSCelulares.Models.Producto
{
    public class ProductoDTO
    {
        public int Id { get; set; }
        public string Marca { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public string? IMEI { get; set; }
        public string Estado { get; set; } = string.Empty;
        public string NombreCategoria { get; set; } = string.Empty;
        public int CategoriaId { get; set; }
    }
}
