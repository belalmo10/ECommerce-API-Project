using E_Commerce.Domain.Common;
using E_Commerce.Domain.Contracts;
using E_Commerce.Infrastructure.Data;
using E_Commerce.Infrastructure.Specifiacations;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Infrastructure.Repositories
{
    internal class GenericRepositories<TEntity, TKey> : IGenericRepositories<TEntity , TKey> where TEntity : BaseEntity<TKey>
    {
        private readonly StoreDbContext _context;

        public GenericRepositories(StoreDbContext context)
        {
            _context = context;
        }
        public void Add(TEntity entity)
        {
            _context.Set<TEntity>().Add(entity);
        }

        public async Task<int> CountAsync(ISpecification<TEntity , TKey> spec , CancellationToken ct)
        {
            var query = SpecificationEvaluator.CreateQuery(_context.Set<TEntity>() , spec);
            return await query.CountAsync(ct);
        }

        public void Delete(TEntity entity)
        {
            _context.Set<TEntity>().Remove(entity);
        }

        public async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct = default)
        {
            return await _context.Set<TEntity>().ToListAsync(ct);
        }

        public async Task<IReadOnlyList<TEntity>> GetAllAsync(ISpecification<TEntity , TKey> spec , CancellationToken ct)
        {

            var query = SpecificationEvaluator.CreateQuery(_context.Set<TEntity>() , spec);

            return await query.ToListAsync(ct);
        }

        public async Task<TEntity?> GetByIdAsync(TKey id , CancellationToken ct = default)
        {
            return await _context.Set<TEntity>().FindAsync(id , ct);
        }

        public async Task<TEntity?> GetByIdAsync(ISpecification<TEntity , TKey> spec , CancellationToken ct = default)
        {
            var query = SpecificationEvaluator.CreateQuery(_context.Set<TEntity>() , spec);

            return await query.FirstOrDefaultAsync();
        }

        public void Update(TEntity entity)
        {
            _context.Set<TEntity>().Update(entity);
        }
    }
}
