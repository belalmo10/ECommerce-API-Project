using AutoMapper;
using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Orders;
using E_Commerce.Application.Specifications;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Orders;
using E_Commerce.Domain.Entities.Products;

namespace E_Commerce.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IBasketRepository _basketRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public OrderService(IBasketRepository basketRepository , IUnitOfWork unitOfWork , IMapper mapper)
        {
            _basketRepository = basketRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<Result<OrderToReturnDto>> CreateOrderAsync(OrderDto orderDto , string email , CancellationToken ct = default)
        {
            // Retrieves the basket and validates its existence.
            var basket = await _basketRepository.GetBasketAsync(orderDto.basketId , ct);
            // Check BasketId Not == Null
            if ( basket == null )
                return Result<OrderToReturnDto>.Fail(Error.NotFound("Basket Not Found" , $"Basket With Id {orderDto.basketId} Not Found"));
            // Check Basket Contain Items
            if ( basket.Items.Count == 0 )
                return Result<OrderToReturnDto>.Fail(Error.NotFound("No Item Not Found" , $"Basket With Id {orderDto.basketId} Not ContainAny Item"));


            var orderRepo = _unitOfWork.GetRepository<Order , Guid>();
            var productRepo = _unitOfWork.GetRepository<Product , int>();
            var existingOrder = await orderRepo.GetByIdAsync(new PaymentIntentSpec(basket.PaymentIntentId) , ct);
            if ( existingOrder != null )
                orderRepo.Delete(existingOrder);


            // Creates a list of order items by fetching product details from the database and validating each product.
            var OrderItems = new List<OrderItem>(basket.Items.Count);
            var productIds = basket.Items.Select(b => b.Id).ToHashSet();
            var products = (await _unitOfWork.GetRepository<Product , int>()
                                  .GetAllAsync(new ProductWithIdSpecification(productIds) , ct)).ToDictionary(b => b.Id);
            foreach ( var item in basket.Items )
            {
                if ( !products.TryGetValue(item.Id , out var product) )
                    return Result<OrderToReturnDto>.Fail(Error.NotFound("Product Not Found" , $"Product With Id {item.Id} Not Found"));

                OrderItems.Add(new OrderItem()
                {
                    Price = product.Price ,
                    Quantity = item.Quantity ,

                    Product = new ProductItemOrdered()
                    {
                        productName = product.Name ,
                        PictureUrl = product.PictureUrl ,
                        ProductId = product.Id
                    }
                });
            }

            // Ship To Address
            var Address = _mapper.Map<OrderAddress>(orderDto.ShipToAddress);

            // Delivery Method
            var deliveryMethod = await _unitOfWork.GetRepository<DeliveryMethod , int>().GetByIdAsync(orderDto.DeliveryMethodId , ct);
            if ( deliveryMethod == null )
                return Result<OrderToReturnDto>.Fail(Error.NotFound("Delivery Method Not Found" , $"Delivery Method With Id {orderDto.DeliveryMethodId} Not Found"));

            // SubTotal 
            var subTotal = OrderItems.Sum(b => b.Price * b.Quantity);

            var order = new Order(basket.PaymentIntentId , email , Address , OrderItems , deliveryMethod , subTotal);

            _unitOfWork.GetRepository<Order , Guid>().Add(order);
            var res = await _unitOfWork.SaveChangeAsync(ct);
            if ( res == 0 )
                return Result<OrderToReturnDto>.Fail(Error.Failure("Order Save Failure" , $"Can Not Create Order"));
            else
            {
                await _basketRepository.DeleteBasketAsync(orderDto.basketId , ct);
                return Result<OrderToReturnDto>.Ok(_mapper.Map<OrderToReturnDto>(order));
            }
        }

        public async Task<Result<IReadOnlyList<DeliveryMethodDto>>> GetAllDeliveryMethodsAsync(CancellationToken cancellationToken = default)
        {
            var deliveryMethods = await _unitOfWork.GetRepository<DeliveryMethod , int>().GetAllAsync(cancellationToken);
            return Result<IReadOnlyList<DeliveryMethodDto>>.Ok(_mapper.Map<IReadOnlyList<DeliveryMethodDto>>(deliveryMethods));
        }

        public async Task<Result<IReadOnlyList<OrderToReturnDto>>> GetAllOrdersAsync(string email , CancellationToken cancellationToken = default)
        {
            var orders = await _unitOfWork.GetRepository<Order , Guid>()
                .GetAllAsync(new OrderSpecifications(email) , cancellationToken);
            return Result<IReadOnlyList<OrderToReturnDto>>.Ok(_mapper.Map<IReadOnlyList<OrderToReturnDto>>(orders));
        }

        public async Task<Result<OrderToReturnDto>> GetOrderByIdAndEmailAsync(Guid id , string email , CancellationToken cancellationToken = default)
        {
            var order = await _unitOfWork.GetRepository<Order , Guid>().GetByIdAsync(new OrderSpecifications(id , email) , cancellationToken);
            if ( order == null )
                return Result<OrderToReturnDto>.Fail(Error.NotFound("Order Not Found" , $"Order With Id {id} Is Not Found"));
            return Result<OrderToReturnDto>.Ok(_mapper.Map<OrderToReturnDto>(order));
        }
    }
}

