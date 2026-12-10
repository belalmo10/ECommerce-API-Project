using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Baskets;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{
    public class BasketsController : ApiBaseController
    {
        private readonly IBasketService _service;

        public BasketsController(IBasketService service)
        {
            _service = service;
        }

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(BasketDto) , StatusCodes.Status200OK)]
        public async Task<ActionResult<BasketDto>> GetBasket(string Id , CancellationToken ct)
        {
            var basket = await _service.GetBasketAsync(Id , ct);
            return ToActionResult(basket);
        }

        [HttpPost]
        public async Task<ActionResult<BasketDto>> CreateOrUpdateBasket(BasketDto basket , CancellationToken ct)
        {
            var result = await _service.CreateOrUpdateBasketAsync(basket , ct: ct);
            return ToActionResult(result);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> DeleteBasket(string Id , CancellationToken ct)
        {
            var basket = await _service.DeleteBasketAsync(Id , ct);
            return ToActionResult(basket);
        }
    }
}
