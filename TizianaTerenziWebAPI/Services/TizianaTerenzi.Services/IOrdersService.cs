namespace TizianaTerenzi.Services
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using TizianaTerenzi.Services.Models;

    public interface IOrdersService
    {
        //Task CreateOrderAsync(string userId, IEnumerable<OrderProductServiceModel> orderProducts);
        Task<OrderServiceModel> CreateOrderAsync(string userId, IEnumerable<OrderProductServiceModel> orderProducts);

        Task DeleteProductOrdersAsync(string productId);

        IEnumerable<OrderServiceModel> GetUserOrders(string userId);

        bool Exists(string orderId);
    }
}
