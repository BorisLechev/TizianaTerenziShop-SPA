namespace TizianaTerenzi.WebAPI.Helpers
{
    using AutoMapper;
    using System.Linq;
    using TizianaTerenzi.Data.Models;
    using TizianaTerenzi.Services.Models;
    using TizianaTerenzi.Web.BindingModels;
    using TizianaTerenzi.Web.ViewModels;
    using TizianaTerenzi.Web.ViewModels.Account.FacebookModels;
    using TizianaTerenzi.Web.ViewModels.Notes;
    using TizianaTerenzi.Web.ViewModels.Orders;
    using TizianaTerenzi.Web.ViewModels.FragranceGroups;
    using TizianaTerenzi.Web.ViewModels.Products;
    using TizianaTerenzi.Web.ViewModels.ProductTypes;
    using TizianaTerenzi.Web.ViewModels.DiscountCodes;
    using TizianaTerenzi.Web.ViewModels.Subscribe;

    public class MappingConfiguration : Profile
    {
        public MappingConfiguration()
        {
            this.CreateMap<RegisterBindingModel, ApplicationUser>();
            this.CreateMap<FacebookUserData, ApplicationUser>();

            this.CreateMap<Review, ReviewServiceModel>()
                .ForMember(dest => dest.ReviewText, opt => opt.MapFrom(src => src.ReviewText))
                .ForMember(dest => dest.IssuerUsername, opt => opt.MapFrom(src => src.Issuer.UserName));
            this.CreateMap<ReviewServiceModel, ReviewViewModel>();

            this.CreateMap<Product, ProductServiceModel>()
                .ForMember(dest => dest.Notes, opt => opt.MapFrom(src => src.Notes.Select(note => note.Note)));
            //.ForMember(dest => dest.TopNotes, opt => opt.MapFrom(src => src.TopNotes.Select(note => note.Note)))
            //.ForMember(dest => dest.MiddleNotes, opt => opt.MapFrom(src => src.MiddleNotes.Select(note => note.Note)))
            //.ForMember(dest => dest.BaseNotes, opt => opt.MapFrom(src => src.BaseNotes.Select(note => note.Note)));

            this.CreateMap<ProductServiceModel, Product>()
                .ForMember(dest => dest.Notes, opt => opt.MapFrom(src => src.Notes.Select(n => new ProductsNotes
                //.ForMember(dest => dest.TopNotes, opt => opt.MapFrom(src => src.TopNotes.Select(n => new ProductsNotes
                {
                    NoteId = n.Id
                })))
                //.ForMember(dest => dest.MiddleNotes, opt => opt.MapFrom(src => src.MiddleNotes.Select(n => new ProductsNotes
                //{
                //    NoteId = n.Id
                //})))
                //.ForMember(dest => dest.BaseNotes, opt => opt.MapFrom(src => src.BaseNotes.Select(n => new ProductsNotes
                //{
                //    NoteId = n.Id
                //})))
                .ForMember(dest => dest.ProductType, opt => opt.Ignore())
                .ForMember(dest => dest.FragranceGroup, opt => opt.Ignore());
            this.CreateMap<ProductServiceModel, ProductViewModel>()
                .ForMember(dest => dest.ProductType, opt => opt.MapFrom(src => src.ProductType.Name))
                .ForMember(dest => dest.FragranceGroup, opt => opt.MapFrom(src => src.FragranceGroup.Name))
                .ForMember(dest => dest.Notes, opt => opt.MapFrom(src => src.Notes.Select(note => note.Name)));
            //.ForMember(dest => dest.TopNotes, opt => opt.MapFrom(src => src.TopNotes.Select(note => note.Name)));
            //.ForMember(dest => dest.MiddleNotes, opt => opt.MapFrom(src => src.MiddleNotes.Select(note => note.Name)))
            //.ForMember(dest => dest.BaseNotes, opt => opt.MapFrom(src => src.BaseNotes.Select(note => note.Name)));

            this.CreateMap<ProductType, ProductTypeServiceModel>();
            this.CreateMap<FragranceGroup, FragranceGroupServiceModel>();

            this.CreateMap<Note, NoteServiceModel>();
            this.CreateMap<NoteServiceModel, NoteViewModel>();
            this.CreateMap<ProductsNotes, ProductsNotesServiceModel>();

            //this.CreateMap<ProductsTopNotes, TopNoteServiceModel>();
            //this.CreateMap<ProductsMiddleNotes, MiddleNoteServiceModel>();
            //this.CreateMap<ProductsBaseNotes, BaseNoteServiceModel>();
            //this.CreateMap<ProductsNotes, ProductsTopNotes>();
            //this.CreateMap<ProductsNotes, ProductsMiddleNotes>();
            //this.CreateMap<ProductsNotes, ProductsBaseNotes>();

            this.CreateMap<FragranceGroup, FragranceGroupsViewModel>();
            this.CreateMap<ProductType, ProductTypesViewModel>();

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
            this.CreateMap<OrderStatus, OrderStatusServiceModel>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name));
            this.CreateMap<OrderServiceModel, OrderViewModel>()
                .ForMember(dest => dest.IssuedOn, opt => opt.MapFrom(src => src.IssuedOn))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.Name));
            this.CreateMap<Order, OrderStatus>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Status.Id));

            this.CreateMap<DiscountCode, DiscountCodeServiceModel>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name));
            this.CreateMap<DiscountCodeServiceModel, DiscountCodesViewModel>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name));

            this.CreateMap<Subscriber, SubscribeServiceModel>()
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email));
            this.CreateMap<SubscribeServiceModel, SubscribeViewModel>()
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email));
        }
    }
}
