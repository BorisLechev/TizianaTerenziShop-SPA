namespace TizianaTerenzi.Services
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using TizianaTerenzi.Data.Models;
    using TizianaTerenzi.Services.Models;

    public interface IFragranceGroupsService
    {
        Task<bool> CreateFragranceGroupAsync(FragranceGroupServiceModel fragranceGroupServiceModel);

        Task CreateFragranceGroupsRangeAsync(IEnumerable<FragranceGroupServiceModel> fragranceGroups);

        IQueryable<FragranceGroup> GetAllFragranceGroups(); // vzema vsichki Product types ot bazata

        FragranceGroup FindByNameAsync(string fragranceGroupName);

        bool Any();
    }
}
