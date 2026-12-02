using E_Commerce.Domain.Common;
using E_Commerce.Domain.Contracts;
using E_Commerce.Infrastructure.Data;
using E_Commerce.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Infrastructure.Repositories
{
    internal class GenericRepository<TEntity, TKey>(StoreDbContext dbContext)
        : IGenericRepository<TEntity, TKey>
        where TEntity : BaseEntity<TKey>
    {
        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default) =>
            await dbContext.Set<TEntity>().ToListAsync(ct);

        public async Task<IEnumerable<TEntity>> GetAllAsync(
            ISpecifications<TEntity, TKey> specification,
            CancellationToken ct = default
        )
        {
            var query = specification.CreateQuery(dbContext.Set<TEntity>());
            return await query.ToListAsync(ct);
        }

        public async Task<TEntity?> GetByIdAsync(TKey id, CancellationToken ct = default) =>
            await dbContext.Set<TEntity>().FindAsync(id, ct);

        public async Task<TEntity?> GetByIdAsync(
            ISpecifications<TEntity, TKey> specification,
            CancellationToken ct = default
        )
        {
            var query = specification.CreateQuery(dbContext.Set<TEntity>());
            return await query.FirstOrDefaultAsync(ct);
        }

        public void Add(TEntity entity) => dbContext.Set<TEntity>().Add(entity);

        public void Update(TEntity entity) => dbContext.Set<TEntity>().Update(entity);

        public void Delete(TEntity entity) => dbContext.Set<TEntity>().Remove(entity);

        public async Task<int> CountAsync(CancellationToken ct = default)
        {
            return await dbContext.Set<TEntity>().CountAsync(ct);
        }

        public async Task<int> CountAsync(
            ISpecifications<TEntity, TKey> specification,
            CancellationToken ct = default
        )
        {
            var criteria = specification.Criteria ?? (x => true);
            return await dbContext.Set<TEntity>().CountAsync(criteria, ct);
        }
    }
}
