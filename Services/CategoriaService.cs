using POSCelulares.Abstractions.Interfaces.Repositories;
using POSCelulares.Abstractions.Interfaces.Services;
using POSCelulares.Entities;
using POSCelulares.Models.Categoria;

namespace POSCelulares.Services
{
    public class CategoriaService(ICategoriaRepository categoriaRepository)
        : GenericService<int, SaveCategoriaDTO, CategoriaDTO, Categoria>(categoriaRepository), ICategoriaService
    {
    }
}
