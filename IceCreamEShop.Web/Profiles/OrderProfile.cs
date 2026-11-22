using AutoMapper;
using IceCreamEShop.Core.DTOs.Order;
using IceCreamEShop.Web.ViewModels.Order;

namespace IceCreamEShop.Web.Profiles
{
    public class OrderProfile : Profile
    {
        public OrderProfile()
        {
            CreateMap<CreateItemViewModel, CreateOrderItemDto>();
            CreateMap<CreateOrderViewModel, CreateOrderDto>();
            CreateMap<GetOrderDto, GetOrderViewModel>();
            CreateMap<GetOrderItemDto, GetOrderItemViewModel>();
            CreateMap<PaymentRequestViewModel, PaymentRequestDto>();
            CreateMap<LinePayConfirmViewModel, LinePayConfirmDto>();
            CreateMap<LinePayPackageViewModel, LinePayPackageDto>()
                .ForMember(dest => dest.Products, opt => opt.MapFrom(src => src.Products));
            CreateMap<LinePayPackageItemsViewModel, LinePayPackageItemsDto>();
            CreateMap<UnpaidOrderDto, UnpaidOrderViewModel>();
            CreateMap<UserOrderDto, UserOrderViewModel>();
        }
    }
}
