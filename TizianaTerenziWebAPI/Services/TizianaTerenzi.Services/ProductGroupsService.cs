namespace TizianaTerenzi.Services
{
    using AutoMapper;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using TizianaTerenzi.Data.Common;
    using TizianaTerenzi.Data.Models;
    using TizianaTerenzi.Services.Models;

    public class ProductGroupsService : IProductGroupsService
    {
        private readonly IRepository<ProductGroup> productGroupsRepository;

        private readonly IMapper mapper;

        public ProductGroupsService(IRepository<ProductGroup> productGroupsRepository, IMapper mapper)
        {
            this.productGroupsRepository = productGroupsRepository;
            this.mapper = mapper;
        }

        public bool Any()
        {
            return this.productGroupsRepository.All().Any();
        }

        public async Task<bool> CreateProductGroupAsync(ProductGroupServiceModel productGroupServiceModel)
        {
            ProductGroup productGroup = new ProductGroup
            {
                Name = productGroupServiceModel.Name
            };

            await this.productGroupsRepository.AddAsync(productGroup);
            int result = await this.productGroupsRepository.SaveChangesAsync();

            return result > 0;
        }

        public async Task CreateProductGroupsRangeAsync(IEnumerable<ProductGroupServiceModel> productGroups)
        {
            IEnumerable<ProductGroup> groups = productGroups
                .Select(productGroup => new ProductGroup()
                {
                    Name = productGroup.Name
                });

            await this.productGroupsRepository.AddRangeAsync(groups);
            await this.productGroupsRepository.SaveChangesAsync();
        }

        public ProductGroup FindByNameAsync(string productGroupName)
        {
            return this.productGroupsRepository
                .All()
                .SingleOrDefault(group => group.Name == productGroupName);
        }

        public IQueryable<ProductGroup> GetAllProductGroups()
        {
            return this.productGroupsRepository
                .All()
                .OrderBy(productGroup => productGroup.Name);
        }
    }
}
