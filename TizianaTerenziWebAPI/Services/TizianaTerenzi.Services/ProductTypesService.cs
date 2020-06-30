namespace TizianaTerenzi.Services
{
    using Microsoft.EntityFrameworkCore;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using TizianaTerenzi.Data.Common;
    using TizianaTerenzi.Data.Models;
    using TizianaTerenzi.Services.Models;

    public class ProductTypesService : IProductTypesService
    {
        private readonly IRepository<ProductType> productsTypesRepository;

        public ProductTypesService(IRepository<ProductType> productsTypesRepository)
        {
            this.productsTypesRepository = productsTypesRepository;
        }

        public bool Any()
        {
            return this.productsTypesRepository
                .All()
                .Any();
        }

        public async Task<bool> CreateProductTypeAsync(ProductTypeServiceModel productTypeServiceModel)
        {
            ProductType productType = new ProductType
            {
                Name = productTypeServiceModel.Name
            };

            await this.productsTypesRepository.AddAsync(productType);
            int result = await this.productsTypesRepository.SaveChangesAsync();

            return result > 0;
        }

        public async Task CreateProductTypesRangeAsync(IEnumerable<ProductTypeServiceModel> productTypes)
        {
            IEnumerable<ProductType> types = productTypes
                .Select(productType => new ProductType()
                {
                    Name = productType.Name
                });

            await this.productsTypesRepository.AddRangeAsync(types);
            await this.productsTypesRepository.SaveChangesAsync();
        }

        public ProductType FindByNameAsync(string productTypeName)
        {
            return this.productsTypesRepository
                .All()
                .AsNoTracking()
                .SingleOrDefault(type => type.Name == productTypeName);
        }

        public IQueryable<ProductType> GetAllProductTypes()
        {
            return this.productsTypesRepository
                .All()
                .AsNoTracking();
        }
    }
}
