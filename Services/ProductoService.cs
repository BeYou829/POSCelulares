using POSCelulares.Abstractions.Interfaces.Repositories;
using POSCelulares.Abstractions.Interfaces.Services;
using POSCelulares.Entities;
using POSCelulares.Models.Producto;

namespace POSCelulares.Services
{
    public class ProductoService(IProductoRepository productoRepository)
        : GenericService<int, SaveProductoDTO, ProductoDTO, Producto>(productoRepository), IProductoService
    {
    }
}
