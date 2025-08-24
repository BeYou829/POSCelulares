using POSCelulares.Abstractions.Interfaces.Repositories;
using POSCelulares.Data.Contexts;
using POSCelulares.Entities;

namespace POSCelulares.Data.Repositories
{
    public class CategoriaRepository(PosDbContext context) : GenericRepository<int, Categoria>(context), ICategoriaRepository
    {
    }
}
