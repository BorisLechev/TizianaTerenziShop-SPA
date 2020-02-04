namespace TizianaTerenzi.WebAPI.Helpers
{
    using AutoMapper;
    using TizianaTerenzi.Data.Models;
    using TizianaTerenzi.Web.BindingModels;

    public class MappingConfiguration : Profile
    {
        public MappingConfiguration()
        {
            this.CreateMap<RegisterBindingModel, ApplicationUser>();
        }
    }
}
