using E_Commerce.Domain.Common;

namespace E_Commerce.Domain.Contracts
{
    public interface IGenericRepositories<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        void Add(TEntity entity);
        void Update(TEntity entity);
        void Delete(TEntity entity);
        Task<TEntity?> GetByIdAsync(TKey id , CancellationToken ct);
        Task<TEntity?> GetByIdAsync(ISpecification<TEntity , TKey> spec , CancellationToken ct = default);
        Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct);
        Task<IReadOnlyList<TEntity>> GetAllAsync(ISpecification<TEntity , TKey> spec , CancellationToken ct);
        Task<int> CountAsync(ISpecification<TEntity , TKey> spec , CancellationToken ct);
    }
}
