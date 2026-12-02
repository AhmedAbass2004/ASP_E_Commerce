using E_Commerce.Domain.Common;
using E_Commerce.Domain.Contracts;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Infrastructure.Extensions
{
    internal static class SpecificationsExtensions
    {
        public static IQueryable<TEntity> CreateQuery<TEntity, TKey>(
            this ISpecifications<TEntity, TKey> spec,
            IQueryable<TEntity> query
        )
            where TEntity : BaseEntity<TKey>
        {
            if (spec.Criteria is not null)
                query = query.Where(spec.Criteria);

            if (spec.IncludeExpressions.Any())
                query = spec.IncludeExpressions.Aggregate(
                    query,
                    (current, expression) => current.Include(expression)
                );

            if (spec.OrderBy is not null)
                query = query.OrderBy(spec.OrderBy);
            else if (spec.OrderByDescending is not null)
                query = query.OrderByDescending(spec.OrderByDescending);

            if (spec.IsPagingEnabled)
                query = query.Skip(spec.Skip).Take(spec.Take);

            return query;
        }
    }
}
