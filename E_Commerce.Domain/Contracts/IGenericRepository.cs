using E_Commerce.Domain.Common;

namespace E_Commerce.Domain.Contracts
{
    public interface IGenericRepository<TEntity, TKey>
        where TEntity : BaseEntity<TKey>
    {
        Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default);
        Task<IEnumerable<TEntity>> GetAllAsync(
            ISpecifications<TEntity, TKey> specification,
            CancellationToken ct = default
        );
        Task<TEntity?> GetByIdAsync(TKey id, CancellationToken ct = default);
        Task<TEntity?> GetByIdAsync(
            ISpecifications<TEntity, TKey> specification,
            CancellationToken ct = default
        );
        void Add(TEntity entity);
        void Update(TEntity entity);
        void Delete(TEntity entity);
        Task<int> CountAsync(CancellationToken ct = default);
        Task<int> CountAsync(
            ISpecifications<TEntity, TKey> specification,
            CancellationToken ct = default
        );
    }
}
