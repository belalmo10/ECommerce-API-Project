using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Orders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{
    public class OrdersController : ApiBaseController
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<OrderToReturnDto>> CreateOrder([FromBody] OrderDto orderDto , CancellationToken cancellationToken)
        => ToActionResult(await _orderService.CreateOrderAsync(orderDto , GetEmailFromToken() , cancellationToken));

        [HttpGet("deliveryMethods")]
        public async Task<ActionResult<IReadOnlyList<DeliveryMethodDto>>> GetDeliveryMethods(CancellationToken cancellationToken)
            => ToActionResult(await _orderService.GetAllDeliveryMethodsAsync(cancellationToken));

        [Authorize]
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<OrderToReturnDto>>> GetAllOrders(CancellationToken cancellationToken)
            => ToActionResult(await _orderService.GetAllOrdersAsync(GetEmailFromToken() , cancellationToken));

        [Authorize]
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<OrderToReturnDto>> GetOrderById(Guid id , CancellationToken cancellationToken)
            => ToActionResult(await _orderService.GetOrderByIdAndEmailAsync(id , GetEmailFromToken() , cancellationToken));
    }
}
