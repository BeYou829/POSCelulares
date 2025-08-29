using Mapster;
using POSCelulares.Abstractions.Interfaces.Repositories;
using POSCelulares.Abstractions.Interfaces.Services;
using POSCelulares.Shared;
using System.Linq.Expressions;

namespace POSCelulares.Services
{
    public class GenericService<TKey, TSaveEntityDTO, TEntityDTO, TEntity>(IGenericRepository<TKey, TEntity> genericRepository)
        : IGenericService<TKey, TSaveEntityDTO, TEntityDTO, TEntity>
        where TEntity : class
        where TSaveEntityDTO : class
        where TEntityDTO : class
    {
        public async Task<Result> ActiveAsync(TKey key)
        {
            return await genericRepository.ActivateAsync(key);
        }

        public virtual async Task<Result> AddAsync(TSaveEntityDTO entity)
        {
            return await genericRepository.AddAsync(entity.Adapt<TEntity>());
        }

        public virtual async Task<Result> DeactivateAsync(TKey key)
        {
            return await genericRepository.DeactivateAsync(key);
        }

        public async Task<Result> DeleteAsync(TKey key)
        {
            return await genericRepository.DeleteAsync(key);
        }

        public async Task<Result<bool>> ExistsAsync(TKey key)
        {
            return await genericRepository.ExistsAsync(key);
        }

        public async Task<Result<ICollection<TEntityDTO>>> FindAsync(Expression<Func<TEntityDTO, bool>> predicate)
        {
            return default;
        }

        public async Task<Result<ICollection<TEntityDTO>>> GetAllAsync()
        {
            var entities = await genericRepository.GetAllAsync();
            var dtos = entities.Value.Adapt<ICollection<TEntityDTO>>();
            return Result<ICollection<TEntityDTO>>.Ok(dtos);
        }

        public async Task<Result<TEntityDTO>> GetByIdAsync(TKey key)
        {
            return Result<TEntityDTO>.Ok(await genericRepository.GetByIdAsync(key)
                .ContinueWith(task => task.Result.Adapt<TEntityDTO>()));
        }

        public async Task<Result> UpdateAsync(TKey key, TSaveEntityDTO entity)
        {
            var updated = await genericRepository.UpdateAsync(key, entity.Adapt<TEntity>());
            return updated;
        }
    }
}
