namespace TizianaTerenzi.Services
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using TizianaTerenzi.Data.Models;
    using TizianaTerenzi.Services.Models;

    public interface IOrderStatusesService
    {
        Task<bool> CreateOrderStatusAsync(OrderStatusServiceModel orderStatusServiceModel);

        Task CreateOrderStatusesRangeAsync(IEnumerable<OrderStatusServiceModel> orderStatuses);

        IQueryable<OrderStatus> GetAllOrderStatuses(); // vzema vsichki Product types ot bazata

        OrderStatusServiceModel FindByNameAsync(string orderStatusName);

        bool Any();
    }
}
