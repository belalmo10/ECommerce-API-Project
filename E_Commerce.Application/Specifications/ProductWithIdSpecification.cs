using E_Commerce.Domain.Entities.Products;

namespace E_Commerce.Application.Specifications
{
    public class ProductWithIdSpecification : BaseSpecification<Product , int>
    {
        public ProductWithIdSpecification(HashSet<int> ProductIds) : base(b => ProductIds.Contains(b.Id))
        {
        }
    }
}
