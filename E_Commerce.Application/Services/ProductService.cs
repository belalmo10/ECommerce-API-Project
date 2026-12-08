using AutoMapper;
using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Products;
using E_Commerce.Application.Specifications;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Products;

namespace E_Commerce.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProductService(IUnitOfWork unitOfWork ,
                              IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<Result<IReadOnlyList<BrandDto>>> GetAllBrandsAsync(CancellationToken ct = default)
        {
            var brands = await _unitOfWork.GetRepository<ProductBrand , int>().GetAllAsync(ct);
            var data = _mapper.Map<IReadOnlyList<BrandDto>>(brands);
            return Result<IReadOnlyList<BrandDto>>.Ok(data);
        }

        public async Task<Result<PaginatedResult<ProductDto>>> GetAllProductsAsync(ProductQueryParams queryParams , CancellationToken ct = default)
        {
            var spec = new ProductWithTypeAndBrandSpec(queryParams);
            var products = await _unitOfWork.GetRepository<Product , int>().GetAllAsync(spec , ct);
            var data = _mapper.Map<IReadOnlyList<ProductDto>>(products);
            var countSpecs = new ProductCountSpecification(queryParams);
            var count = await _unitOfWork.GetRepository<Product , int>().CountAsync(countSpecs , ct);
            var reult = new PaginatedResult<ProductDto>(queryParams.PageSize , queryParams.PageIndex , count , data);
            return Result<PaginatedResult<ProductDto>>.Ok(reult);
        }

        public async Task<Result<IReadOnlyList<TypeDto>>> GetAllTypesAsync(CancellationToken ct = default)
        {
            var types = await _unitOfWork.GetRepository<ProductType , int>().GetAllAsync(ct);
            return Result<IReadOnlyList<TypeDto>>.Ok(_mapper.Map<IReadOnlyList<TypeDto>>(types));
        }

        public async Task<Result<ProductDto>> GetProductByIdAsync(int Id , CancellationToken ct = default)
        {
            var spec = new ProductWithTypeAndBrandSpec(Id);
            var product = await _unitOfWork.GetRepository<Product , int>().GetByIdAsync(spec , ct);
            if ( product == null )
                return Result<ProductDto>.Fail(Error.NotFound("Product.NotFound" , $"Product With Id -> {Id} Not Found"));

            return Result<ProductDto>.Ok(_mapper.Map<ProductDto>(product));
        }
    }
}
