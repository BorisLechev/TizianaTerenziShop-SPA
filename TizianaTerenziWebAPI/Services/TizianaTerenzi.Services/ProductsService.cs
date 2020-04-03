namespace TizianaTerenzi.Services
{
    using AutoMapper;
    using Microsoft.EntityFrameworkCore;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using TizianaTerenzi.Data.Common;
    using TizianaTerenzi.Data.Models;
    using TizianaTerenzi.Services.Models;

    public class ProductsService : IProductsService
    {
        private readonly IMapper mapper;

        private readonly IRepository<Product> productsRepository;

        public ProductsService(IRepository<Product> productsRepository, IMapper mapper)
        {
            this.productsRepository = productsRepository;
            this.mapper = mapper;
        }

        public bool Any()
        {
            return this.productsRepository
                .All()
                .Any();
        }

        public async Task CreateProductAsync(ProductServiceModel productServiceModel)
        {
            var product = this.mapper.Map<Product>(productServiceModel);

            await this.productsRepository.AddAsync(product);
            await this.productsRepository.SaveChangesAsync();
        }

        public async Task CreateProductsRangeAsync(IEnumerable<ProductServiceModel> productsServiceModel)
        {
            var products = productsServiceModel
                .Select(p => this.mapper.Map<Product>(p));

            await this.productsRepository.AddRangeAsync(products);
            await this.productsRepository.SaveChangesAsync();
        }

        public async Task EditProductAsync(ProductServiceModel productServiceModel)
        {
            var product = this.mapper.Map<Product>(productServiceModel);

            this.productsRepository.Update(product);
            await this.productsRepository.SaveChangesAsync();
        }

        public async Task DeleteProductAsync(string productId)
        {
            var product = this.productsRepository
                .All()
                .Single(product => product.Id == productId);

            this.productsRepository.Delete(product);
            await this.productsRepository.SaveChangesAsync();
        }

        public bool Exists(string productId)
        {
            return this.productsRepository
                .All()
                .Any(product => product.Id == productId);
        }

        public IEnumerable<ProductServiceModel> GetAllProducts(string criteria = null)
        {
            var products = this.productsRepository
                .All()
                .AsNoTracking()
                .Include(p => p.ProductType)
                .Include(p => p.FragranceGroup)
                .Include(p => p.Notes)
                //.Include(p => p.TopNotes)
                //.Include(p => p.MiddleNotes)
                //.Include(p => p.BaseNotes)
                .ThenInclude(pi => pi.Note)
                .Include(p => p.Reviews)
                //.AsEnumerable() // Entity Framework Core >= 3.0.0
                .Select(p => this.mapper.Map<ProductServiceModel>(p))
                .ToList();

            return products;
        }
    }
}
