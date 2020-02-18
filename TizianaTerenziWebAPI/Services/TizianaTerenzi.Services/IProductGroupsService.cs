namespace TizianaTerenzi.Services
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using TizianaTerenzi.Data.Models;
    using TizianaTerenzi.Services.Models;

    public interface IProductGroupsService
    {
        Task<bool> CreateProductGroupAsync(ProductGroupServiceModel productGroupServiceModel);

        Task CreateProductGroupsRangeAsync(IEnumerable<ProductGroupServiceModel> productTypes);

        IQueryable<ProductGroup> GetAllProductGroups(); // vzema vsichki Product types ot bazata

        ProductGroup FindByNameAsync(string productGroupName);

        bool Any();
    }
}
