using Wallet.Entities;

namespace Wallet.Repositories;

public interface IRepository<TEntity> where TEntity : BaseEntity
{
    Task<TEntity?> GetAsync(Guid id);
    Task<List<TEntity>> GetAllAsync(bool asNoTracking = false);
    Task<TEntity> CreateAsync(TEntity user);
    Task UpdateAsync(TEntity user);
    Task DeleteAsync(TEntity user);
}