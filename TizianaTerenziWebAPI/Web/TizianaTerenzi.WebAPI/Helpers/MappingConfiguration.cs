namespace TizianaTerenzi.WebAPI.Helpers
{
    using AutoMapper;
    using TizianaTerenzi.Data.Models;
    using TizianaTerenzi.Web.BindingModels;
    using TizianaTerenzi.Web.ViewModels;

    public class MappingConfiguration : Profile
    {
        public MappingConfiguration()
        {
            this.CreateMap<RegisterBindingModel, ApplicationUser>();

            this.CreateMap<Review, ReviewViewModel>()
                .ForMember(dest => dest.ReviewText, opt => opt.MapFrom(src => src.Text))
                .ForMember(dest => dest.IssuerUsername, opt => opt.MapFrom(src => src.Issuer.UserName));
        }
    }
}
