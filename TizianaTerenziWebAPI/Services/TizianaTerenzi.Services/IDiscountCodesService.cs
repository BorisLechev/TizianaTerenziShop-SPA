namespace TizianaTerenzi.Services
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using TizianaTerenzi.Services.Models;

    public interface IDiscountCodesService
    {
        Task CreateDiscountCodeAsync(DiscountCodeServiceModel discountCodeServiceModel);

        Task DeleteDiscountCodeAsync(string discountCodeId);

        IEnumerable<DiscountCodeServiceModel> GetAllDiscountCodes();

        DiscountCodeServiceModel FindByNameAsync(string discountCodeName);

        bool Any();

        bool Exists(string discountCodeId);
    }
}
