using POSCelulares.Shared;
using System.Linq.Expressions;

namespace POSCelulares.Abstractions.Interfaces.Repositories
{
    public interface IGenericRepository<TKey, T> where T : class
    {
        Task<Result> AddAsync(T entity);
        Task<Result> UpdateAsync(TKey key, T entity);
        Task<Result> DeleteAsync(TKey key);
        Task<Result<T>> GetByIdAsync(TKey key);
        Task<Result<ICollection<T>>> GetAllAsync();
        Task<Result<ICollection<T>>> FindAsync(Expression<Func<T, bool>> predicate);
        Task<Result<bool>> ExistsAsync(TKey key);
        Task<Result> DeactivateAsync(TKey key);
        Task<Result> ActivateAsync(TKey key);
    }
}
