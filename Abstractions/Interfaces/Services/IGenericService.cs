using POSCelulares.Shared;
using System.Linq.Expressions;

namespace POSCelulares.Abstractions.Interfaces.Services
{
    public interface IGenericService<TKey, TSaveEntityDTO, TEntityDTO, TEntity>
    {
        Task<Result> AddAsync(TSaveEntityDTO entity);
        Task<Result> UpdateAsync(TKey key, TSaveEntityDTO entity);
        Task<Result> DeleteAsync(TKey key);
        Task<Result<TEntityDTO>> GetByIdAsync(TKey key);
        Task<Result<ICollection<TEntityDTO>>> GetAllAsync();
        Task<Result<ICollection<TEntityDTO>>> FindAsync(Expression<Func<TEntityDTO, bool>> predicate);
        Task<Result<bool>> ExistsAsync(TKey key);
        Task<Result> DeactivateAsync(TKey key);
        Task<Result> ActiveAsync(TKey key);
    }
}
