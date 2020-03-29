namespace TizianaTerenzi.Services
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using TizianaTerenzi.Services.Models;

    public interface IProductsService
    {
        Task CreateProductAsync(ProductServiceModel product); // Product

        Task CreateProductsRangeAsync(IEnumerable<ProductServiceModel> productServiceModels); // Product

        Task EditProductAsync(ProductServiceModel product);

        IEnumerable<ProductServiceModel> GetAllProducts(string criteria = null); // Product

        bool Any();

        bool Exists(string productId);
    }
}
