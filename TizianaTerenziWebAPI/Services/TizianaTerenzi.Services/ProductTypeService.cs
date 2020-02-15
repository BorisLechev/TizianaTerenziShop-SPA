namespace TizianaTerenzi.Services
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using TizianaTerenzi.Data.Common;
    using TizianaTerenzi.Data.Models;
    using TizianaTerenzi.Services.Models;

    public class ProductTypeService : IProductTypeService
    {
        private readonly IRepository<ProductType> productsTypesRepository;

        public ProductTypeService(IRepository<ProductType> productsTypesRepository)
        {
            this.productsTypesRepository = productsTypesRepository;
        }

        public bool Any()
        {
            return this.productsTypesRepository.All().Any();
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

        public IQueryable<ProductType> GetAllProductTypes()
        {
            return this.productsTypesRepository.All();
        }
    }
}
