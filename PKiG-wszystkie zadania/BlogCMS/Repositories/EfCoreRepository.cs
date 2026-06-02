using Microsoft.EntityFrameworkCore;
using BlogCMS.Data;
using BlogCMS.Interfaces;

namespace BlogCMS.Repositories;

public class EfCoreRepository<T>(BlogDbContext context) : IRepository<T> where T : class
{
    private readonly DbSet<T> _entities = context.Set<T>();

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _entities.AsNoTracking().ToListAsync();
    }

    public async Task<T?> GetByIdAsync(int id)
    {
        return await _entities.FindAsync(id);
    }

    public async Task<int> AddAsync(T entity)
    {
        await _entities.AddAsync(entity);
        await context.SaveChangesAsync();
        return GetPrimaryKeyValue(entity);
    }

    public async Task<bool> UpdateAsync(T entity)
    {
        var existingEntity = await FindTrackedEntityAsync(entity);
        if (existingEntity is null)
        {
            return false;
        }

        context.Entry(existingEntity).CurrentValues.SetValues(entity);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _entities.FindAsync(id);
        if (entity is null)
        {
            return false;
        }

        _entities.Remove(entity);
        await context.SaveChangesAsync();
        return true;
    }

    private async Task<T?> FindTrackedEntityAsync(T entity)
    {
        var primaryKey = context.Model.FindEntityType(typeof(T))?.FindPrimaryKey();
        var keyProperty = primaryKey?.Properties.SingleOrDefault();
        if (keyProperty is null)
        {
            return null;
        }

        var entityId = entity.GetType().GetProperty(keyProperty.Name)?.GetValue(entity);
        if (entityId is null)
        {
            return null;
        }

        return await _entities.FindAsync(entityId);
    }

    private int GetPrimaryKeyValue(T entity)
    {
        var primaryKey = context.Model.FindEntityType(typeof(T))?.FindPrimaryKey();
        var keyProperty = primaryKey?.Properties.SingleOrDefault();
        var value = keyProperty is null
            ? null
            : entity.GetType().GetProperty(keyProperty.Name)?.GetValue(entity);

        return value is int id ? id : 0;
    }
}
