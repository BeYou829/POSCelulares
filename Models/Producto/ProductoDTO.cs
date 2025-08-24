namespace POSCelulares.Models.Producto
{
    public class ProductoDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Código { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public string NombreCategoria { get; set; }
        //public Categoria Categoria { get; set; }
        public string? IMEI { get; set; }
    }
}
