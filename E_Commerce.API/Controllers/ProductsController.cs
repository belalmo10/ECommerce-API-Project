using E_Commerce.API.Attributes;
using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Products;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{
    public class ProductsController : ApiBaseController
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        [RadisCache(90)]
        public async Task<ActionResult<PaginatedResult<ProductDto>>> GetAllProducts([FromQuery] ProductQueryParams queryParams , CancellationToken ct = default)
        {
            var products = await _productService.GetAllProductsAsync(queryParams , ct);
            return ToActionResult(products);
        }


        [Authorize]
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ProductDto) , StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails) , StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ProductDto>> GetProductById(int id , CancellationToken ct = default)
        {
            var product = await _productService.GetProductByIdAsync(id , ct);
            return ToActionResult(product);
        }
        [HttpGet("brands")]
        public async Task<ActionResult<IReadOnlyList<BrandDto>>> GetAllBrands(CancellationToken ct = default)
        {
            var brands = await _productService.GetAllBrandsAsync(ct);
            return ToActionResult(brands);
        }
        [HttpGet("types")]
        public async Task<ActionResult<IReadOnlyList<TypeDto>>> GetAllTypes(CancellationToken ct = default)
        {
            var types = await _productService.GetAllTypesAsync(ct);
            return ToActionResult(types);
        }

    }
}
