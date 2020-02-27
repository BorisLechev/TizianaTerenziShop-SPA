namespace TizianaTerenzi.WebAPI.Helpers
{
    using AutoMapper;
    using TizianaTerenzi.Data.Models;
    using TizianaTerenzi.Services.Models;
    using TizianaTerenzi.Web.BindingModels;
    using TizianaTerenzi.Web.ViewModels;
    using TizianaTerenzi.Web.ViewModels.Orders;

    public class MappingConfiguration : Profile
    {
        public MappingConfiguration()
        {
            this.CreateMap<RegisterBindingModel, ApplicationUser>();

            this.CreateMap<Review, ReviewViewModel>()
                .ForMember(dest => dest.ReviewText, opt => opt.MapFrom(src => src.Text))
                .ForMember(dest => dest.IssuerUsername, opt => opt.MapFrom(src => src.Issuer.UserName));

            this.CreateMap<OrderProductBindingModel, OrderProductServiceModel>();
            this.CreateMap<OrderProductServiceModel, OrderProductViewModel>();
            this.CreateMap<OrderProductServiceModel, OrderProduct>()
                .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Id, opt => opt.Ignore());
            this.CreateMap<OrderProduct, OrderProductServiceModel>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ProductId))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Product.Name));
            this.CreateMap<Order, OrderServiceModel>()
                .ForMember(dest => dest.IssuerEmail, opt => opt.MapFrom(src => src.Issuer.Email))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status))
                .ForMember(dest => dest.OrderProducts, opt => opt.MapFrom(src => src.Products));
            this.CreateMap<OrderServiceModel, OrderViewModel>()
                .ForMember(dest => dest.IssuedOn, opt => opt.MapFrom(src => src.IssuedOn));
            this.CreateMap<Order, OrderStatus>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Status));
        }
    }
}
