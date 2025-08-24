using POSCelulares.Entities;
using POSCelulares.Models.Producto;

namespace POSCelulares.Abstractions.Interfaces.Services
{
    public interface IProductoService : IGenericService<int, SaveProductoDTO, ProductoDTO, Producto>
    {
    }
}
