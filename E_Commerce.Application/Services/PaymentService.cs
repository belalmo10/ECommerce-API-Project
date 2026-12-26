using AutoMapper;
using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Baskets;
using E_Commerce.Application.Specifications;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Orders;
using E_Commerce.Domain.Entities.Products;
using Microsoft.Extensions.Options;

namespace E_Commerce.Application.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IBasketRepository _basketRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPaymentGateway _paymentGateway;
        private readonly PaymentGatewaySettings _stripe;
        private readonly IMapper _mapper;

        public PaymentService(IBasketRepository basketRepository ,
                              IUnitOfWork unitOfWork ,
                              IPaymentGateway paymentGateway ,
                              IOptions<PaymentGatewaySettings> stripeSettings ,
                              IMapper mapper)
        {
            _basketRepository = basketRepository;
            _unitOfWork = unitOfWork;
            _paymentGateway = paymentGateway;
            _stripe = stripeSettings.Value;
            _mapper = mapper;
        }
        public async Task<Result<BasketDto>> CreateOrUpdatePaymentIntentAsync(string basketId , CancellationToken ct = default)
        {
            var basket = await _basketRepository.GetBasketAsync(basketId , ct);

            if ( basket == null )
                return Result<BasketDto>.Fail(Error.NotFound("Basket Not Found" , $"Basket With Id {basketId} Is Not Found"));

            if ( basket.Items.Count == 0 )
                return Result<BasketDto>.Fail(Error.Validation("Basket is Empty" , $"Can Not Create Order With Basket With Id {basketId}"));


            var productRepo = _unitOfWork.GetRepository<Product , int>();
            var productIds = basket.Items.Select(i => i.Id).ToHashSet();
            var products = (await productRepo.GetAllAsync(new ProductWithIdSpecification(productIds) , ct)).ToDictionary(x => x.Id);

            foreach ( var item in basket.Items )
            {
                if ( !products.TryGetValue(item.Id , out var product) )
                    return Result<BasketDto>.Fail(Error.NotFound("Product Not Found" , $"Product With Id {item.Id} Is Not Found "));

                item.Price = product.Price;
            }


            var deliveryRepo = _unitOfWork.GetRepository<DeliveryMethod , int>();
            var deliveryMethod = await deliveryRepo.GetByIdAsync(basket.DeliveryMethodId.Value , ct);
            if ( deliveryMethod == null )
                return Result<BasketDto>.Fail(Error.NotFound("Delivery Method Not Found" , $"DeliveryMethod With Id {basket.DeliveryMethodId} Is Not Found "));


            basket.ShippingPrice = deliveryMethod.Price;
            var subtotal = basket.Items.Sum(i => i.Quantity * i.Price);
            var amount = (long) Math.Round((subtotal + deliveryMethod.Price) * 100m);
            if ( !string.IsNullOrEmpty(basket.PaymentIntentId) )
            {
                await _paymentGateway.UpdatePaymentIntentAsync(amount , basket.PaymentIntentId , ct);
            }
            else
            {
                var result = await _paymentGateway.CreatePaymentIntentAsync(amount , _stripe.DefaultCurrency , ct);
                basket.PaymentIntentId = result.PaymentIntentId;
                basket.ClientSecret = result.ClientSecret;
            }
            await _basketRepository.CreateOrUpdateBasketAsync(basket , default , ct);
            return Result<BasketDto>.Ok(_mapper.Map<BasketDto>(basket));
        }


        public async Task PaymentSucceeded(string paymentIntentId)
        {
            var orderRepo = _unitOfWork.GetRepository<Order , Guid>();

            var order = await orderRepo.GetByIdAsync(new PaymentIntentSpec(paymentIntentId));

            if ( order == null )
                return;
            order.Status = OrderStatus.PaymentReceived;

            await _unitOfWork.SaveChangeAsync();
        }


        public async Task PaymentFailed(string paymentIntentId)
        {
            var orderRepo = _unitOfWork.GetRepository<Order , Guid>();

            var order = await orderRepo.GetByIdAsync(new PaymentIntentSpec(paymentIntentId));

            if ( order == null )
                return;

            order.Status = OrderStatus.PaymentFailed;

            await _unitOfWork.SaveChangeAsync();
        }
    }
}
