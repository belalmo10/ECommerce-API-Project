using AutoMapper;
using E_Commerce.Application.DTOs.Orders;
using E_Commerce.Domain.Entities.Orders;
using Microsoft.Extensions.Options;

namespace E_Commerce.Application.Profiles
{
    internal class OrderItemPictureUrlResolver : IValueResolver<OrderItem , OrderItemDto , string>
    {
        private readonly UrlSettings _setting;

        public OrderItemPictureUrlResolver(IOptions<UrlSettings> options)
        {
            _setting = options.Value;
        }
        public string Resolve(OrderItem source , OrderItemDto destination , string destMember , ResolutionContext context)
        {
            var baseUrl = _setting.BaseUrl.TrimEnd('/');
            var path = source.Product.PictureUrl.TrimStart('/');
            return $"{baseUrl}/Files/{path}";
        }
    }
}
