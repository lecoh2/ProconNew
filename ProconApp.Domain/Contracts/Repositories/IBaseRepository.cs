using System.Linq.Expressions;

namespace ProconApp.Domain.Contracts.Repositories
{
    public interface IBaseRepository<TEntity, TID>
        where TEntity : class
    {
        Task AddAsync(TEntity entity);
        Task UpdateAsync(TEntity entity);
        Task RemoveAsync(TEntity entity);
        Task<TEntity?> GetByIdAsync(TID id);
        Task<List<TEntity>> GetAllAsync();
        Task<List<TEntity>> GetAllAsync(Expression<Func<TEntity, bool>> predicate);
        Task<List<TEntity>> GetAllOrderedByAsync<TKey>(Expression<Func<TEntity, TKey>> orderBy);
        Task<(List<TEntity> Data, int TotalRecords)> GetAllAsync(
            Expression<Func<TEntity, bool>> predicate,
            int pageNumber,
            int pageSize
        );
    }
}
