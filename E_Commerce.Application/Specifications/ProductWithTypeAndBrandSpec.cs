using E_Commerce.Application.Common;
using E_Commerce.Domain.Entities.Products;

namespace E_Commerce.Application.Specifications
{
    internal class ProductWithTypeAndBrandSpec : BaseSpecification<Product , int>
    {
        public ProductWithTypeAndBrandSpec(ProductQueryParams queryParams)
        : base(p => (!queryParams.BrandId.HasValue || p.BrandId == queryParams.BrandId.Value)
           && (!queryParams.TypeId.HasValue || p.TypeId == queryParams.TypeId.Value)
           && (string.IsNullOrWhiteSpace(queryParams.SearchValue) || p.Name.ToLower().Contains(queryParams.SearchValue.ToLower())))
        {
            AddInclude(b => b.ProductType);
            AddInclude(b => b.ProductBrand);

            switch ( queryParams.Sort )
            {
                case ProductSortingOptions.NameAsc:
                    AddOrderBy(b => b.Name);
                    break;
                case ProductSortingOptions.NameDesc:
                    AddOrderByDesc(b => b.Name);
                    break;
                case ProductSortingOptions.PriceAsc:
                    AddOrderBy(b => b.Price);
                    break;
                case ProductSortingOptions.PriceDesc:
                    AddOrderByDesc(b => b.Price);
                    break;
                default:
                    AddOrderBy(b => b.Id);
                    break;
            }
            ApplyPaginated(queryParams.PageSize , queryParams.PageIndex);
        }
        public ProductWithTypeAndBrandSpec(int id) : base(p => p.Id == id)
        {
            AddInclude(b => b.ProductType);
            AddInclude(b => b.ProductBrand);
        }
    }
}
