using POSCelulares.Entities;
using POSCelulares.Models.Producto;
using POSCelulares.Shared;

namespace POSCelulares.Abstractions.Interfaces.Services
{
    public interface IProductoService : IGenericService<int, SaveProductoDTO, ProductoDTO, Producto>
    {
        Task<Result<decimal>> GetProductsTotalValue();
        Task<Result<ICollection<ProductoDTO>>> GetProductsFilterBy(string filter);
        Task<byte[]> GenerarReporteAsync(string formato);
    }
}
