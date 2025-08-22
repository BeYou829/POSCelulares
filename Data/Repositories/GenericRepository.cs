using Microsoft.EntityFrameworkCore;
using POSCelulares.Abstractions.Interfaces.Repositories;
using POSCelulares.Data.Contexts;
using POSCelulares.Shared;
using System.Linq.Expressions;

namespace POSCelulares.Data.Repositories
{
    public class GenericRepository<TKey, TEntity>(PosDbContext context)
        : IGenericRepository<TKey, TEntity> where TEntity : class
    {
        public async Task<Result> ActivateAsync(TKey key)
        {
            var entity = await context.Set<TEntity>().FindAsync(key);
            if (entity == null)
                return Result.Failure("Entidad no encontrada.");

            context.Entry(entity).Property<bool>("IsActive").CurrentValue = true;
            await context.SaveChangesAsync();
            return Result.Ok("Entidad activada correctamente.");
        }
        public async Task<Result> AddAsync(TEntity entity)
        {
            try
            {
                await context.Set<TEntity>().AddAsync(entity);
                await context.SaveChangesAsync();
                return Result.Ok();
            }
            catch (Exception ex)
            {
                return Result.Failure($"Error al agregar entidad: {ex.Message}");
            }
        }
        public async Task<Result> DeactivateAsync(TKey key)
        {
            var entity = await context.Set<TEntity>().FindAsync(key);
            if (entity == null)
                return Result.Failure("Entidad no encontrada.");

            context.Entry(entity).Property<bool>("IsActive").CurrentValue = false;
            await context.SaveChangesAsync();
            return Result.Ok("Entidad desactivada correctamente.");
        }
        public async Task<Result> DeleteAsync(TKey key)
        {
            var entity = await context.Set<TEntity>().FindAsync(key);
            if (entity == null)
                return Result.Failure("Entidad no encontrada.");

            context.Remove(entity);
            await context.SaveChangesAsync();
            return Result.Ok("Entidad eliminada correctamente.");
        }
        public async Task<Result<bool>> ExistsAsync(TKey key)
        {
            var entity = await context.Set<TEntity>().FindAsync(key);
            return Result<bool>.Ok(entity != null);
        }
        public async Task<Result<ICollection<TEntity>>> GetAllAsync()
        {
            try
            {
                var entities = await context
                    .Set<TEntity>()
                    .Where(e => EF.Property<bool>(e, "IsActive") == true)
                    .ToListAsync();

                return Result<ICollection<TEntity>>.Ok(entities);
            }
            catch (Exception ex)
            {
                return Result<ICollection<TEntity>>.Failure($"Error al recuperar entidades: {ex.Message}");
            }
        }
        public async Task<Result<TEntity>> GetByIdAsync(TKey key)
        {
            var entity = await context.Set<TEntity>().FindAsync(key);
            if (entity == null)
                return Result<TEntity>.Failure("Entidad no encontrada.");

            return Result<TEntity>.Ok(entity);
        }
        public async Task<Result> UpdateAsync(TKey key, TEntity entity)
        {
            var existingEntity = await context.Set<TEntity>().FindAsync(key);

            if (existingEntity is null)
                return Result.Failure("Entidad no encontrada.");

            context.Entry(existingEntity).CurrentValues.SetValues(entity);
            await context.SaveChangesAsync();
            return Result.Ok("Entidad actualizada correctamente.");
        }
        public async Task<Result<ICollection<TEntity>>> FindAsync(Expression<Func<TEntity, bool>> predicate)
        {
            try
            {
                var entities = await context.Set<TEntity>()
                    .Where(predicate)
                    .ToListAsync();

                return Result<ICollection<TEntity>>.Ok(entities);
            }
            catch (Exception ex)
            {
                return Result<ICollection<TEntity>>.Failure($"Error en búsqueda: {ex.Message}");
            }
        }
    }
}
