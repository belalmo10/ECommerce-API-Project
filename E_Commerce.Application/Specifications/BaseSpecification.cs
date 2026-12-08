using E_Commerce.Domain.Common;
using E_Commerce.Domain.Contracts;
using System.Linq.Expressions;

namespace E_Commerce.Application.Specifications
{
    public abstract class BaseSpecification<TEntity, TKey> : ISpecification<TEntity , TKey> where TEntity : BaseEntity<TKey>
    {
        public ICollection<Expression<Func<TEntity , object>>> IncludeExpressions { get; } = [];

        public Expression<Func<TEntity , bool>> Criteria { get; private set; }

        public Expression<Func<TEntity , object>> OrderByExpression { get; private set; }

        public Expression<Func<TEntity , object>> OrderByDescExpression { get; private set; }

        public int Take { get; private set; }

        public int Skip { get; private set; }

        public bool IsPaginated { get; private set; }

        protected void ApplyPaginated(int pageSize , int pageIndex)
        {
            IsPaginated = true;
            Take = pageSize;
            Skip = (pageIndex - 1) * pageSize;
        }

        protected BaseSpecification(Expression<Func<TEntity , bool>> condition)
        {
            Criteria = condition;
        }

        protected void AddOrderBy(Expression<Func<TEntity , object>> expression)
        {
            OrderByExpression = expression;
        }

        protected void AddOrderByDesc(Expression<Func<TEntity , object>> expression)
        {
            OrderByDescExpression = expression;
        }

        protected void AddInclude(Expression<Func<TEntity , object>> include)
        {
            IncludeExpressions.Add(include);
        }
    }
}
