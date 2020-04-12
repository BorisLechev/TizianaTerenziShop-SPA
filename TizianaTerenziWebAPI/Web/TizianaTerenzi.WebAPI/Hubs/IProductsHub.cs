namespace TizianaTerenzi.WebAPI.Hubs
{
    using System.Threading.Tasks;
    using TizianaTerenzi.Web.ViewModels.Products;

    public interface IProductsHub
    {
        Task BroadcastProduct(ProductViewModel product);
    }
}
