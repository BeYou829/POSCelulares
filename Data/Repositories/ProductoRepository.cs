using POSCelulares.Abstractions.Interfaces.Repositories;
using POSCelulares.Data.Contexts;
using POSCelulares.Entities;

namespace POSCelulares.Data.Repositories
{
    public class ProductoRepository(PosDbContext context) : GenericRepository<int, Producto>(context), IProductoRepository
    {
    }
}
