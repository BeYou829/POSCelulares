using POSCelulares.Entities.Common;

namespace POSCelulares.Entities
{
    public class Categoria : BaseAuditable
    {
        public string Nombre { get; set; }
        public ICollection<Producto> Productos { get; set; } = new List<Producto>();
    }
}
