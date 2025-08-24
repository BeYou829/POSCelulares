using POSCelulares.Entities;
using POSCelulares.Models.Categoria;

namespace POSCelulares.Abstractions.Interfaces.Services
{
    public interface ICategoriaService : IGenericService<int, SaveCategoriaDTO, CategoriaDTO, Categoria>
    {
    }
}
