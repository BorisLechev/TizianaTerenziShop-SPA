namespace TizianaTerenzi.Services
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using TizianaTerenzi.Services.Models;

    public interface IProductsService
    {
        Task CreateProductAsync(ProductServiceModel product); // Product

        Task CreateProductsRangeAsync(IEnumerable<ProductServiceModel> productServiceModels); // Product

        Task EditProductAsync(ProductServiceModel product);

        Task DeleteProductAsync(string productId);

        IEnumerable<ProductServiceModel> GetAllProducts(string criteria = null); // Product

        bool Any();

        bool Exists(string productId);
    }
}
