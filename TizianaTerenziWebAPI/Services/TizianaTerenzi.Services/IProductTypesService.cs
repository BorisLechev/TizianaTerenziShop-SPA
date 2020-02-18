namespace TizianaTerenzi.Services
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using TizianaTerenzi.Data.Models;
    using TizianaTerenzi.Services.Models;

    public interface IProductTypesService
    {
        Task<bool> CreateProductTypeAsync(ProductTypeServiceModel productTypeServiceModel);

        Task CreateProductTypesRangeAsync(IEnumerable<ProductTypeServiceModel> productTypes);

        IQueryable<ProductType> GetAllProductTypes(); // vzema vsichki Product types ot bazata

        ProductType FindByNameAsync(string productTypeName);

        bool Any();
    }
}
