namespace TizianaTerenzi.Services
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using TizianaTerenzi.Data.Models;

    public interface IProductsService
    {
        Task CreateProductAsync(Product product);

        Task CreateProductsRangeAsync(IEnumerable<Product> productServiceModels);

        IQueryable<Product> GetAllProducts(string criteria = null);

        bool Any();

        bool Exists(string productId);
    }
}
