using AutoMapper;
using E_Commerce.Application.DTOs.Identity;
using E_Commerce.Application.DTOs.Orders;
using E_Commerce.Domain.Entities.Orders;

namespace E_Commerce.Application.Profiles
{
    public class OrderProfile : Profile
    {
        public OrderProfile()
        {
            CreateMap<AddressDto , OrderAddress>().ReverseMap();

            CreateMap<Order , OrderToReturnDto>()
                     .ForMember(src => src.DeliveryMethod , opt => opt.MapFrom(des => des.DeliveryMethod.ShortName))
                     .ForMember(src => src.DeliveryMethodCost , opt => opt.MapFrom(des => des.DeliveryMethod.Price));

            CreateMap<OrderItem , OrderItemDto>()
                     .ForMember(x => x.ProductId , o => o.MapFrom(c => c.Product.ProductId))
                     .ForMember(x => x.productName , o => o.MapFrom(c => c.Product.productName))
                     .ForMember(x => x.Price , o => o.MapFrom(c => c.Price))
                     .ForMember(x => x.PictureUrl , o => o.MapFrom<OrderItemPictureUrlResolver>());

            CreateMap<DeliveryMethod , DeliveryMethodDto>();

        }
    }

}
