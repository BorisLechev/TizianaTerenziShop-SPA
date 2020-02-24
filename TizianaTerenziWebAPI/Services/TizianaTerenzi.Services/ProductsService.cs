namespace TizianaTerenzi.Services
{
    using Microsoft.EntityFrameworkCore;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using TizianaTerenzi.Data.Common;
    using TizianaTerenzi.Data.Models;

    public class ProductsService : IProductsService
    {
        private readonly IRepository<Product> productsRepository;

        public ProductsService(IRepository<Product> productsRepository)
        {
            this.productsRepository = productsRepository;
        }

        public bool Any()
        {
            return this.productsRepository.All().Any();
        }

        public async Task CreateProductAsync(Product product)
        {
            await this.productsRepository.AddAsync(product);
            await this.productsRepository.SaveChangesAsync();
        }

        public async Task CreateProductsRangeAsync(IEnumerable<Product> productsServiceModel)
        {
            await this.productsRepository.AddRangeAsync(productsServiceModel);
            await this.productsRepository.SaveChangesAsync();
        }

        public bool Exists(string productId)
        {
            return this.productsRepository.All().Any(product => product.Id == productId);
        }

        public IQueryable<Product> GetAllProducts(string criteria = null)
        {
            return this.productsRepository
                .All();
        }
    }
}
