using AutoMapper;
using Domain;
using OrderDomain;
using OrderDomain.Mediators;

namespace OrderInfrastructure.DTOS
{
    public class OrderMappingProfile : Profile
    {
        public OrderMappingProfile()
        {

            CreateMap<Order, OrderDto>()
                .ForMember(dest => dest.TotalAmount, opt => opt.MapFrom(src => src.Items.Sum(i => i.Quantity * i.UnitPrice)));

            CreateMap<OrderItem, OrderItemDto>();

            CreateMap<CreateOrderCommand, Order>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.OrderDate, opt => opt.Ignore())
                .ForMember(dest => dest.TotalAmount, opt => opt.Ignore())
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.Items));

            CreateMap<OrderItemDto, OrderItem>();

            CreateMap<OrderItem, OrderItemDto>().ReverseMap();
            CreateMap<Order, CreateOrderCommand>().ReverseMap();
        }
    }
}
