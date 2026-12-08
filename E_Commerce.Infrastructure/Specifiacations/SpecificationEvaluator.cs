using E_Commerce.Domain.Common;
using E_Commerce.Domain.Contracts;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Infrastructure.Specifiacations
{
    internal static class SpecificationEvaluator
    {
        public static IQueryable<TEntity> CreateQuery<TEntity, Tkey>(IQueryable<TEntity> inputQuery , ISpecification<TEntity , Tkey> spec) where TEntity : BaseEntity<Tkey>
        {
            var query = inputQuery;

            if ( spec.Criteria != null )
            {
                query = query.Where(spec.Criteria);
            }

            if ( spec.IncludeExpressions.Any() )
            {
                query = spec.IncludeExpressions.Aggregate(query , (current , nextExp) => current.Include(nextExp));
            }

            if ( spec.OrderByExpression != null )
            {
                query = query.OrderBy(spec.OrderByExpression);
            }
            else if ( spec.OrderByDescExpression != null )
            {
                query = query.OrderByDescending(spec.OrderByDescExpression);
            }

            if ( spec.IsPaginated )
            {
                query = query.Skip(spec.Skip).Take(spec.Take);
            }

            return query;
        }
    }
}
