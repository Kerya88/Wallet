using Microsoft.EntityFrameworkCore;
using Wallet.Contexts;
using Wallet.Entities;

namespace Wallet.Repositories.Impl;

public class BaseRepository<TEntity>(WalletContext context, ILogger<BaseRepository<TEntity>> logger) : IRepository<TEntity> where TEntity : BaseEntity
{
    protected DbSet<TEntity> Set => context.Set<TEntity>();
    protected readonly string EntityName = typeof(TEntity).Name;
    
    public async Task<TEntity?> GetAsync(Guid id)
    {
        return await Set.FindAsync(id);
    }
    
    public async Task<List<TEntity>> GetAllAsync(bool asNoTracking = false)
    {
        return await (asNoTracking ? Set.AsNoTracking() : Set).ToListAsync();
    }
    
    public async Task<TEntity> CreateAsync(TEntity entity)
    {
        Set.Add(entity);
        await context.SaveChangesAsync();
        
        logger.LogInformation("{Entity} {Id} registered", EntityName, entity.Id);
        
        return entity;
    }

    public async Task UpdateAsync(TEntity entity)
    {
        Set.Update(entity);
        await context.SaveChangesAsync();
        
        logger.LogInformation("{Entity} {Id} updated", EntityName, entity.Id);
    }
    
    public async Task DeleteAsync(TEntity entity)
    {
        Set.Remove(entity);
        await context.SaveChangesAsync();
        
        logger.LogInformation("{Entity} {Id} deleted", EntityName, entity.Id);
    }
}